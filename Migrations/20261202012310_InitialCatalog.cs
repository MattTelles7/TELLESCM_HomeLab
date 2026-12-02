using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HomeLab.Migrations
{
    /// <inheritdoc />
    public partial class InitialCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FieldNote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldNote", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ServiceCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Services_Categories_ServiceCategoryId",
                        column: x => x.ServiceCategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServiceNote",
                columns: table => new
                {
                    LabServiceId = table.Column<int>(type: "int", nullable: false),
                    FieldNoteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceNote", x => new { x.LabServiceId, x.FieldNoteId });
                    table.ForeignKey(
                        name: "FK_ServiceNote_FieldNote_FieldNoteId",
                        column: x => x.FieldNoteId,
                        principalTable: "FieldNote",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServiceNote_Services_LabServiceId",
                        column: x => x.LabServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Games" },
                    { 2, "Storage & media" },
                    { 3, "Infrastructure" },
                    { 4, "Automation" }
                });

            migrationBuilder.InsertData(
                table: "FieldNote",
                columns: new[] { "Id", "Action", "Title" },
                values: new object[,]
                {
                    { 1, "GameServers", "Game servers" },
                    { 2, "Index", "Inside the lab" },
                    { 3, "MediaServers", "Media & storage" },
                    { 4, "SmartHome", "Smart home" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Name", "Purpose", "ServiceCategoryId" },
                values: new object[,]
                {
                    { 1, "Paper", "Runs a Minecraft Java world and its server-side plugins.", 1 },
                    { 2, "AMP", "Gives a game host a web interface for managing server instances.", 1 },
                    { 3, "Immich", "Organizes photos and videos in a library you host.", 2 },
                    { 4, "TrueNAS", "Manages storage and shares files with other systems.", 2 },
                    { 5, "Jellyfin", "Streams a personal media collection to household devices.", 2 },
                    { 6, "Proxmox VE", "Divides a physical machine into virtual machines and containers.", 3 },
                    { 7, "Grafana", "Plots collected measurements so changes are easier to spot.", 3 },
                    { 8, "Home Assistant", "Connects device states, timers, and household notifications.", 4 },
                    { 9, "MQTT broker", "Passes messages such as a smart plug’s power reading between devices and services.", 4 },
                    { 10, "n8n", "Connects services into workflows, such as routing a completed task to a notification.", 4 },
                    { 11, "Hermes Agent", "An AI assistant to explore for tasks such as summarizing a set of lab notes.", 4 }
                });

            migrationBuilder.InsertData(
                table: "ServiceNote",
                columns: new[] { "FieldNoteId", "LabServiceId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 2, 3 },
                    { 3, 3 },
                    { 2, 4 },
                    { 3, 4 },
                    { 3, 5 },
                    { 2, 6 },
                    { 1, 7 },
                    { 4, 7 },
                    { 4, 8 },
                    { 4, 9 },
                    { 4, 10 },
                    { 2, 11 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FieldNote_Action",
                table: "FieldNote",
                column: "Action",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceNote_FieldNoteId",
                table: "ServiceNote",
                column: "FieldNoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Services_Name",
                table: "Services",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Services_ServiceCategoryId",
                table: "Services",
                column: "ServiceCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ServiceNote");

            migrationBuilder.DropTable(
                name: "FieldNote");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
