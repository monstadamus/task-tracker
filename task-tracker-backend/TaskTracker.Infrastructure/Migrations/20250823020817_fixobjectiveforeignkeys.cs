using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskTracker.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class fixobjectiveforeignkeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_Users_AssignerId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_Users_ReporterId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_AssignerId",
                table: "Objectives");

            migrationBuilder.DropColumn(
                name: "AssignerId",
                table: "Objectives");

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_AssigneeId",
                table: "Objectives",
                column: "AssigneeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_Users_AssigneeId",
                table: "Objectives",
                column: "AssigneeId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_Users_ReporterId",
                table: "Objectives",
                column: "ReporterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_Users_AssigneeId",
                table: "Objectives");

            migrationBuilder.DropForeignKey(
                name: "FK_Objectives_Users_ReporterId",
                table: "Objectives");

            migrationBuilder.DropIndex(
                name: "IX_Objectives_AssigneeId",
                table: "Objectives");

            migrationBuilder.AddColumn<Guid>(
                name: "AssignerId",
                table: "Objectives",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Objectives_AssignerId",
                table: "Objectives",
                column: "AssignerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_Users_AssignerId",
                table: "Objectives",
                column: "AssignerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Objectives_Users_ReporterId",
                table: "Objectives",
                column: "ReporterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
