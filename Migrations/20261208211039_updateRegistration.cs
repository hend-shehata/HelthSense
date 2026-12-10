using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthSense.Migrations
{
    /// <inheritdoc />
    public partial class updateRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MonitoringRelationships_Monitors_MonitorId",
                table: "MonitoringRelationships");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientMedicalItems_MedicalItems_ItemId",
                table: "PatientMedicalItems");

            migrationBuilder.DropIndex(
                name: "IX_MonitoringRelationships_PatientId",
                table: "MonitoringRelationships");

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000001-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000002-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000003-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000004-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000005-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000006-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000065-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000066-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000067-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000068-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("00000069-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("000000c9-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("000000ca-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("000000cb-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("000000cc-0000-0000-0000-000000000000"));

            migrationBuilder.DeleteData(
                table: "MedicalItems",
                keyColumn: "Id",
                keyValue: new Guid("000000cd-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MonitoringRelationships",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RequestedBy",
                table: "MonitoringRelationships",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RelationshipType",
                table: "MonitoringRelationships",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "MedicalItems",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MedicalItems",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringRelationships_PatientId_MonitorId",
                table: "MonitoringRelationships",
                columns: new[] { "PatientId", "MonitorId" },
                unique: true,
                filter: "[Status] IN ('Pending','Accepted')");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalItems_Type_Name",
                table: "MedicalItems",
                columns: new[] { "Type", "Name" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_MonitoringRelationships_Monitors_MonitorId",
                table: "MonitoringRelationships",
                column: "MonitorId",
                principalTable: "Monitors",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PatientMedicalItems_MedicalItems_ItemId",
                table: "PatientMedicalItems",
                column: "ItemId",
                principalTable: "MedicalItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MonitoringRelationships_Monitors_MonitorId",
                table: "MonitoringRelationships");

            migrationBuilder.DropForeignKey(
                name: "FK_PatientMedicalItems_MedicalItems_ItemId",
                table: "PatientMedicalItems");

            migrationBuilder.DropIndex(
                name: "IX_MonitoringRelationships_PatientId_MonitorId",
                table: "MonitoringRelationships");

            migrationBuilder.DropIndex(
                name: "IX_MedicalItems_Type_Name",
                table: "MedicalItems");

            migrationBuilder.AlterColumn<string>(
                name: "Role",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "MonitoringRelationships",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "RequestedBy",
                table: "MonitoringRelationships",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "RelationshipType",
                table: "MonitoringRelationships",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "MedicalItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "MedicalItems",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.InsertData(
                table: "MedicalItems",
                columns: new[] { "Id", "Name", "Type" },
                values: new object[,]
                {
                    { new Guid("00000001-0000-0000-0000-000000000000"), "Diabetes", "Condition" },
                    { new Guid("00000002-0000-0000-0000-000000000000"), "Hypertension", "Condition" },
                    { new Guid("00000003-0000-0000-0000-000000000000"), "Asthma", "Condition" },
                    { new Guid("00000004-0000-0000-0000-000000000000"), "Heart Disease", "Condition" },
                    { new Guid("00000005-0000-0000-0000-000000000000"), "Kidney Disease", "Condition" },
                    { new Guid("00000006-0000-0000-0000-000000000000"), "Thyroid Disorder", "Condition" },
                    { new Guid("00000065-0000-0000-0000-000000000000"), "Metformin", "Medicine" },
                    { new Guid("00000066-0000-0000-0000-000000000000"), "Insulin", "Medicine" },
                    { new Guid("00000067-0000-0000-0000-000000000000"), "Aspirin", "Medicine" },
                    { new Guid("00000068-0000-0000-0000-000000000000"), "Amlodipine", "Medicine" },
                    { new Guid("00000069-0000-0000-0000-000000000000"), "Atorvastatin", "Medicine" },
                    { new Guid("000000c9-0000-0000-0000-000000000000"), "Penicillin", "Allergy" },
                    { new Guid("000000ca-0000-0000-0000-000000000000"), "Peanuts", "Allergy" },
                    { new Guid("000000cb-0000-0000-0000-000000000000"), "Dust", "Allergy" },
                    { new Guid("000000cc-0000-0000-0000-000000000000"), "Pollen", "Allergy" },
                    { new Guid("000000cd-0000-0000-0000-000000000000"), "Latex", "Allergy" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MonitoringRelationships_PatientId",
                table: "MonitoringRelationships",
                column: "PatientId");

            migrationBuilder.AddForeignKey(
                name: "FK_MonitoringRelationships_Monitors_MonitorId",
                table: "MonitoringRelationships",
                column: "MonitorId",
                principalTable: "Monitors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PatientMedicalItems_MedicalItems_ItemId",
                table: "PatientMedicalItems",
                column: "ItemId",
                principalTable: "MedicalItems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
