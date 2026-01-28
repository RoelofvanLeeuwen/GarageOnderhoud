using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GarageOnderhoud.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RefactorOwnerVehicleRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    LicensePlate = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Make = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Model = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Year = table.Column<int>(type: "INTEGER", nullable: false),
                    OwnerId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Owners_OwnerId",
                        column: x => x.OwnerId,
                        principalTable: "Owners",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MaintenanceRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    VehicleId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Headline = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    WorkDescription = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                    MaterialsUsed = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifyDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MaintenanceRecords_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Owners",
                columns: new[] { "Id", "City", "CreatedDate", "DeletedDate", "ModifyDate", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111112"), "Amsterdam", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Jan Jansen", "+31612345678" },
                    { new Guid("22222222-2222-2222-2222-222222222223"), "Rotterdam", new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Piet Pietersen", "+31623456789" },
                    { new Guid("33333333-3333-3333-3333-333333333334"), "Utrecht", new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), null, null, "Klaas Klaassen", "+31634567890" }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "LicensePlate", "Make", "Model", "ModifyDate", "OwnerId", "Year" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "AB123CD", "Toyota", "Corolla", null, new Guid("11111111-1111-1111-1111-111111111112"), 2020 },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2024, 1, 2, 0, 0, 0, 0, DateTimeKind.Utc), null, "XY456ZZ", "Volkswagen", "Golf", null, new Guid("22222222-2222-2222-2222-222222222223"), 2019 },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2024, 1, 3, 0, 0, 0, 0, DateTimeKind.Utc), null, "CD789GH", "BMW", "3 Series", null, new Guid("33333333-3333-3333-3333-333333333334"), 2021 }
                });

            migrationBuilder.InsertData(
                table: "MaintenanceRecords",
                columns: new[] { "Id", "CreatedDate", "DeletedDate", "Headline", "MaterialsUsed", "ModifyDate", "VehicleId", "WorkDescription" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111113"), new DateTime(2024, 2, 15, 10, 30, 0, 0, DateTimeKind.Utc), null, "APK keuring 2024", "", null, new Guid("11111111-1111-1111-1111-111111111111"), "Jaarlijkse APK keuring uitgevoerd" },
                    { new Guid("11111111-1111-1111-1111-111111111114"), new DateTime(2024, 3, 20, 14, 15, 0, 0, DateTimeKind.Utc), null, "Remblokken vervangen", "Bosch remblokken voor en achter", null, new Guid("11111111-1111-1111-1111-111111111111"), "Voor- en achterremblokken vervangen wegens slijtage" },
                    { new Guid("22222222-2222-2222-2222-222222222224"), new DateTime(2024, 2, 10, 9, 0, 0, 0, DateTimeKind.Utc), null, "Olie verversen", "5L Shell Helix 5W-30, Mann oliefilter", null, new Guid("22222222-2222-2222-2222-222222222222"), "Motorolie en oliefilter vervangen volgens onderhoudsschema" },
                    { new Guid("33333333-3333-3333-3333-333333333335"), new DateTime(2024, 4, 5, 11, 30, 0, 0, DateTimeKind.Utc), null, "Airco service", "R134a koudemiddel", null, new Guid("33333333-3333-3333-3333-333333333333"), "Airconditioning systeem gecontroleerd en bijgevuld" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceRecords_VehicleId",
                table: "MaintenanceRecords",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_LicensePlate",
                table: "Vehicles",
                column: "LicensePlate",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_OwnerId",
                table: "Vehicles",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaintenanceRecords");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Owners");
        }
    }
}
