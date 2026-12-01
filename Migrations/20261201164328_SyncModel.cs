using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryOfEquipmentInAPolyclinic.Migrations
{
    /// <inheritdoc />
    public partial class SyncModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_mesta_mesto_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_sotrudniki_otvetstvennyj_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_statusy_oborudovaniya_status_id",
                table: "oborudovanie");

            migrationBuilder.AlterColumn<int>(
                name: "status_id",
                table: "oborudovanie",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "srok_sluzhby_let",
                table: "oborudovanie",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "serijnyj_nomer",
                table: "oborudovanie",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "otvetstvennyj_id",
                table: "oborudovanie",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "model",
                table: "oborudovanie",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "mesto_id",
                table: "oborudovanie",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "data_vypuska",
                table: "oborudovanie",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "data_vvoda",
                table: "oborudovanie",
                type: "datetime(6)",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AddColumn<int>(
                name: "proizvoditel_id",
                table: "oborudovanie",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "tip_id",
                table: "oborudovanie",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EquipmentTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nazvanie = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Opisanie = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EquipmentTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Inventories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nomer = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DataNachala = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DataOkonchaniya = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inventories", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Manufacturers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nazvanie = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Strana = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Kontakt = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Manufacturers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Repairs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OborudovanieId = table.Column<int>(type: "int", nullable: false),
                    DataNachala = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DataOkonchaniya = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Opisanie = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Stoimost = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    IspolnitelId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repairs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Repairs_oborudovanie_OborudovanieId",
                        column: x => x.OborudovanieId,
                        principalTable: "oborudovanie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Repairs_sotrudniki_IspolnitelId",
                        column: x => x.IspolnitelId,
                        principalTable: "sotrudniki",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TipOtcheta = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DataFormirovaniya = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Parametry = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PutKFailu = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nazvanie = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Inn = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Telefon = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Adres = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WriteOffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OborudovanieId = table.Column<int>(type: "int", nullable: false),
                    DataSpisaniya = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    Prichina = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Dokument = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WriteOffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WriteOffs_oborudovanie_OborudovanieId",
                        column: x => x.OborudovanieId,
                        principalTable: "oborudovanie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "InventoryStatements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    InventarizaciyaId = table.Column<int>(type: "int", nullable: false),
                    OborudovanieId = table.Column<int>(type: "int", nullable: false),
                    Nalichie = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Primechanie = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryStatements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InventoryStatements_Inventories_InventarizaciyaId",
                        column: x => x.InventarizaciyaId,
                        principalTable: "Inventories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_InventoryStatements_oborudovanie_OborudovanieId",
                        column: x => x.OborudovanieId,
                        principalTable: "oborudovanie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Consumables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nazvanie = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    EdinicaIzmereniya = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Oststok = table.Column<int>(type: "int", nullable: true),
                    MinOstatok = table.Column<int>(type: "int", nullable: true),
                    PostavshhikId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consumables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consumables_Suppliers_PostavshhikId",
                        column: x => x.PostavshhikId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Contracts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PostavshhikId = table.Column<int>(type: "int", nullable: false),
                    NomerDogovora = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DataDogovora = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    SrokDeystviya = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Summa = table.Column<decimal>(type: "decimal(65,30)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contracts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contracts_Suppliers_PostavshhikId",
                        column: x => x.PostavshhikId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DefectiveSupplies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OborudovanieId = table.Column<int>(type: "int", nullable: false),
                    PostavshhikId = table.Column<int>(type: "int", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Prichina = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Kolichestvo = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectiveSupplies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DefectiveSupplies_Suppliers_PostavshhikId",
                        column: x => x.PostavshhikId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DefectiveSupplies_oborudovanie_OborudovanieId",
                        column: x => x.OborudovanieId,
                        principalTable: "oborudovanie",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "WarehouseItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nazvanie = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Model = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Kolichestvo = table.Column<int>(type: "int", nullable: false),
                    Cena = table.Column<decimal>(type: "decimal(65,30)", nullable: false),
                    PostavshhikId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WarehouseItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WarehouseItems_Suppliers_PostavshhikId",
                        column: x => x.PostavshhikId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "EquipmentTypes",
                columns: new[] { "Id", "Nazvanie", "Opisanie" },
                values: new object[,]
                {
                    { 1, "Диагностическое", "УЗИ, ЭКГ, МРТ" },
                    { 2, "Лабораторное", "Анализаторы, центрифуги" },
                    { 3, "Хирургическое", "Скальпели, аппараты ИВЛ" }
                });

            migrationBuilder.InsertData(
                table: "Manufacturers",
                columns: new[] { "Id", "Kontakt", "Nazvanie", "Strana" },
                values: new object[,]
                {
                    { 1, null, "Mindray", "Китай" },
                    { 2, null, "SCHILLER", "Швейцария" },
                    { 3, null, "Omron", "Япония" }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "Adres", "Email", "Inn", "Nazvanie", "Telefon" },
                values: new object[,]
                {
                    { 1, null, null, "1901234567", "ООО МедТехника", "+7-900-000-00-01" },
                    { 2, null, null, "1907654321", "АО Медизделия", "+7-900-000-00-02" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_oborudovanie_proizvoditel_id",
                table: "oborudovanie",
                column: "proizvoditel_id");

            migrationBuilder.CreateIndex(
                name: "IX_oborudovanie_tip_id",
                table: "oborudovanie",
                column: "tip_id");

            migrationBuilder.CreateIndex(
                name: "IX_Consumables_PostavshhikId",
                table: "Consumables",
                column: "PostavshhikId");

            migrationBuilder.CreateIndex(
                name: "IX_Contracts_PostavshhikId",
                table: "Contracts",
                column: "PostavshhikId");

            migrationBuilder.CreateIndex(
                name: "IX_DefectiveSupplies_OborudovanieId",
                table: "DefectiveSupplies",
                column: "OborudovanieId");

            migrationBuilder.CreateIndex(
                name: "IX_DefectiveSupplies_PostavshhikId",
                table: "DefectiveSupplies",
                column: "PostavshhikId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStatements_InventarizaciyaId",
                table: "InventoryStatements",
                column: "InventarizaciyaId");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryStatements_OborudovanieId",
                table: "InventoryStatements",
                column: "OborudovanieId");

            migrationBuilder.CreateIndex(
                name: "IX_Repairs_IspolnitelId",
                table: "Repairs",
                column: "IspolnitelId");

            migrationBuilder.CreateIndex(
                name: "IX_Repairs_OborudovanieId",
                table: "Repairs",
                column: "OborudovanieId");

            migrationBuilder.CreateIndex(
                name: "IX_WarehouseItems_PostavshhikId",
                table: "WarehouseItems",
                column: "PostavshhikId");

            migrationBuilder.CreateIndex(
                name: "IX_WriteOffs_OborudovanieId",
                table: "WriteOffs",
                column: "OborudovanieId");

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_EquipmentTypes_tip_id",
                table: "oborudovanie",
                column: "tip_id",
                principalTable: "EquipmentTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_Manufacturers_proizvoditel_id",
                table: "oborudovanie",
                column: "proizvoditel_id",
                principalTable: "Manufacturers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_mesta_mesto_id",
                table: "oborudovanie",
                column: "mesto_id",
                principalTable: "mesta",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_sotrudniki_otvetstvennyj_id",
                table: "oborudovanie",
                column: "otvetstvennyj_id",
                principalTable: "sotrudniki",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_statusy_oborudovaniya_status_id",
                table: "oborudovanie",
                column: "status_id",
                principalTable: "statusy_oborudovaniya",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_EquipmentTypes_tip_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_Manufacturers_proizvoditel_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_mesta_mesto_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_sotrudniki_otvetstvennyj_id",
                table: "oborudovanie");

            migrationBuilder.DropForeignKey(
                name: "FK_oborudovanie_statusy_oborudovaniya_status_id",
                table: "oborudovanie");

            migrationBuilder.DropTable(
                name: "Consumables");

            migrationBuilder.DropTable(
                name: "Contracts");

            migrationBuilder.DropTable(
                name: "DefectiveSupplies");

            migrationBuilder.DropTable(
                name: "EquipmentTypes");

            migrationBuilder.DropTable(
                name: "InventoryStatements");

            migrationBuilder.DropTable(
                name: "Manufacturers");

            migrationBuilder.DropTable(
                name: "Repairs");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "WarehouseItems");

            migrationBuilder.DropTable(
                name: "WriteOffs");

            migrationBuilder.DropTable(
                name: "Inventories");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropIndex(
                name: "IX_oborudovanie_proizvoditel_id",
                table: "oborudovanie");

            migrationBuilder.DropIndex(
                name: "IX_oborudovanie_tip_id",
                table: "oborudovanie");

            migrationBuilder.DropColumn(
                name: "proizvoditel_id",
                table: "oborudovanie");

            migrationBuilder.DropColumn(
                name: "tip_id",
                table: "oborudovanie");

            migrationBuilder.AlterColumn<int>(
                name: "status_id",
                table: "oborudovanie",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "srok_sluzhby_let",
                table: "oborudovanie",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "oborudovanie",
                keyColumn: "serijnyj_nomer",
                keyValue: null,
                column: "serijnyj_nomer",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "serijnyj_nomer",
                table: "oborudovanie",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "otvetstvennyj_id",
                table: "oborudovanie",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "oborudovanie",
                keyColumn: "model",
                keyValue: null,
                column: "model",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "model",
                table: "oborudovanie",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<int>(
                name: "mesto_id",
                table: "oborudovanie",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "data_vypuska",
                table: "oborudovanie",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "data_vvoda",
                table: "oborudovanie",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_mesta_mesto_id",
                table: "oborudovanie",
                column: "mesto_id",
                principalTable: "mesta",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_sotrudniki_otvetstvennyj_id",
                table: "oborudovanie",
                column: "otvetstvennyj_id",
                principalTable: "sotrudniki",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_oborudovanie_statusy_oborudovaniya_status_id",
                table: "oborudovanie",
                column: "status_id",
                principalTable: "statusy_oborudovaniya",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
