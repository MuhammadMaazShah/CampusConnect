using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusConnect.Data.Migrations;

public partial class AddWorkflowMetadata : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(WorkflowSchema.Up);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(WorkflowSchema.Down);
    }
}
