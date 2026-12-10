using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthSense.Migrations
{
    /// <inheritdoc />
    public partial class SeedingData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
        }
    }
}
