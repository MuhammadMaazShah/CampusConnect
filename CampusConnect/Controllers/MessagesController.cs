using CampusConnect.Data;
using CampusConnect.Helpers;
using CampusConnect.Models;
using CampusConnect.Services;
using CampusConnect.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusConnect.Controllers;

[Authorize]
public class MessagesController : Controller
{
    private readonly AppDbContext _db;
    private readonly INotificationService _notify;

    public MessagesController(AppDbContext db, INotificationService notify)
    {
        _db = db;
        _notify = notify;
    }

    public async Task<IActionResult> Index()
    {
        var userId = User.GetUserId();
        var messages = await _db.ItemMessages
            .Include(m => m.Item)
            .Include(m => m.Sender)
            .Include(m => m.Recipient)
            .Where(m => m.SenderId == userId || m.RecipientId == userId)
            .OrderByDescending(m => m.SentAt)
            .Take(100)
            .ToListAsync();
        return View(new MessageInboxViewModel { Messages = messages });
    }

    [HttpGet]
    public async Task<IActionResult> Create(int itemId, int? replyToMessageId)
    {
        var item = await _db.Items.Include(i => i.ReportedBy).FirstOrDefaultAsync(i => i.Id == itemId);
        if (item == null) return NotFound();
        if (item.Status is ItemStatus.Pending or ItemStatus.Rejected or ItemStatus.Resolved ||
            item.ReportedById == User.GetUserId()) return Forbid();

        var vm = new ItemMessageFormViewModel { ItemId = item.Id, ItemTitle = item.Title };
        if (replyToMessageId.HasValue)
        {
            var previous = await _db.ItemMessages.Include(m => m.Sender).Include(m => m.Recipient)
                .FirstOrDefaultAsync(m => m.Id == replyToMessageId && m.ItemId == item.Id);
            if (previous == null) return NotFound();
            var userId = User.GetUserId();
            if (previous.SenderId != userId && previous.RecipientId != userId) return Forbid();
            vm.ReplyToMessageId = previous.Id;
            vm.RecipientId = previous.SenderId == userId ? previous.RecipientId : previous.SenderId;
            vm.RecipientName = previous.SenderId == userId
                ? previous.Recipient?.FullName
                : previous.Sender?.FullName;
        }
        else
        {
            vm.RecipientId = item.ReportedById;
            vm.RecipientName = item.ReportedBy?.FullName;
        }
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ItemMessageFormViewModel vm)
    {
        var item = await _db.Items.FirstOrDefaultAsync(i => i.Id == vm.ItemId);
        if (item == null) return NotFound();
        var senderId = User.GetUserId();
        if (item.Status is ItemStatus.Pending or ItemStatus.Rejected or ItemStatus.Resolved) return Forbid();

        int recipientId;
        if (vm.ReplyToMessageId.HasValue)
        {
            var previous = await _db.ItemMessages.FirstOrDefaultAsync(m =>
                m.Id == vm.ReplyToMessageId && m.ItemId == item.Id &&
                (m.SenderId == senderId || m.RecipientId == senderId));
            if (previous == null) return Forbid();
            recipientId = previous.SenderId == senderId ? previous.RecipientId : previous.SenderId;
        }
        else
        {
            if (item.ReportedById == senderId) return Forbid();
            recipientId = item.ReportedById;
        }

        vm.ItemTitle = item.Title;
        if (string.IsNullOrWhiteSpace(vm.Body))
            ModelState.AddModelError(nameof(vm.Body), "Please enter a message.");
        if (!ModelState.IsValid)
        {
            vm.RecipientName = await _db.Users.Where(u => u.Id == recipientId)
                .Select(u => u.FullName).FirstOrDefaultAsync();
            return View(vm);
        }

        var message = new ItemMessage
        {
            ItemId = item.Id,
            SenderId = senderId,
            RecipientId = recipientId,
            Body = vm.Body.Trim()
        };
        _db.ItemMessages.Add(message);
        await _db.SaveChangesAsync();

        var senderName = User.Identity?.Name ?? "A campus member";
        await _notify.NotifyAsync(recipientId,
            $"{senderName} sent you a message about '{item.Title}'.", "/Messages");

        TempData["Success"] = "Your private message was sent.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(int id)
    {
        var message = await _db.ItemMessages.FirstOrDefaultAsync(m => m.Id == id && m.RecipientId == User.GetUserId());
        if (message == null) return NotFound();
        message.IsRead = true;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
