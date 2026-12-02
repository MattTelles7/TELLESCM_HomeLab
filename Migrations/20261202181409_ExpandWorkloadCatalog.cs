using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HomeLab.Migrations
{
    /// <inheritdoc />
    public partial class ExpandWorkloadCatalog : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FieldNote",
                keyColumn: "Id",
                keyValue: 2,
                column: "Title",
                value: "Hosting & networking");

            migrationBuilder.UpdateData(
                table: "FieldNote",
                keyColumn: "Id",
                keyValue: 4,
                column: "Title",
                value: "Automation");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11,
                column: "Purpose",
                value: "An AI assistant to explore for tasks such as summarizing a maintenance log.");

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Name", "Purpose", "ServiceCategoryId" },
                values: new object[,]
                {
                    { 12, "UniFi Network", "Configures VLANs and firewall rules for trusted clients, guests, servers, and IoT devices.", 3 },
                    { 13, "NGINX Proxy Manager", "Routes web requests by hostname to internal services and manages TLS certificates.", 3 },
                    { 14, "TeamSpeak", "Hosts voice channels independently of the Minecraft server process.", 1 },
                    { 15, "Jupyter Notebook", "Runs Python notebooks for examining measurements such as idle power draw.", 3 },
                    { 16, "InfluxDB", "Stores timestamped readings so Grafana can plot watts across a complete appliance cycle.", 3 }
                });

            migrationBuilder.InsertData(
                table: "ServiceNote",
                columns: new[] { "FieldNoteId", "LabServiceId" },
                values: new object[,]
                {
                    { 2, 12 },
                    { 2, 13 },
                    { 1, 14 },
                    { 2, 15 },
                    { 4, 16 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ServiceNote",
                keyColumns: new[] { "FieldNoteId", "LabServiceId" },
                keyValues: new object[] { 2, 12 });

            migrationBuilder.DeleteData(
                table: "ServiceNote",
                keyColumns: new[] { "FieldNoteId", "LabServiceId" },
                keyValues: new object[] { 2, 13 });

            migrationBuilder.DeleteData(
                table: "ServiceNote",
                keyColumns: new[] { "FieldNoteId", "LabServiceId" },
                keyValues: new object[] { 1, 14 });

            migrationBuilder.DeleteData(
                table: "ServiceNote",
                keyColumns: new[] { "FieldNoteId", "LabServiceId" },
                keyValues: new object[] { 2, 15 });

            migrationBuilder.DeleteData(
                table: "ServiceNote",
                keyColumns: new[] { "FieldNoteId", "LabServiceId" },
                keyValues: new object[] { 4, 16 });

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.UpdateData(
                table: "FieldNote",
                keyColumn: "Id",
                keyValue: 2,
                column: "Title",
                value: "Inside the lab");

            migrationBuilder.UpdateData(
                table: "FieldNote",
                keyColumn: "Id",
                keyValue: 4,
                column: "Title",
                value: "Smart home");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11,
                column: "Purpose",
                value: "An AI assistant to explore for tasks such as summarizing a set of lab notes.");
        }
    }
}
