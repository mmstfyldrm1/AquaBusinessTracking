using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccsessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMachineStopEquipment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StopEquipmentId",
                table: "Db_MachineStop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Db_MachineStopEquipment",
                columns: table => new
                {
                    RecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ShiftId = table.Column<int>(type: "int", nullable: true),
                    AppUserId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InUse = table.Column<short>(type: "smallint", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Db_MachineStopEquipment", x => x.RecId);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopEquipment_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopEquipment_Db_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Db_Department",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopEquipment_Db_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Db_Shift",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStop_StopEquipmentId",
                table: "Db_MachineStop",
                column: "StopEquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopEquipment_AppUserId",
                table: "Db_MachineStopEquipment",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopEquipment_DepartmentId",
                table: "Db_MachineStopEquipment",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopEquipment_ShiftId",
                table: "Db_MachineStopEquipment",
                column: "ShiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopEquipment_StopEquipmentId",
                table: "Db_MachineStop",
                column: "StopEquipmentId",
                principalTable: "Db_MachineStopEquipment",
                principalColumn: "RecId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopEquipment_StopEquipmentId",
                table: "Db_MachineStop");

            migrationBuilder.DropTable(
                name: "Db_MachineStopEquipment");

            migrationBuilder.DropIndex(
                name: "IX_Db_MachineStop_StopEquipmentId",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "StopEquipmentId",
                table: "Db_MachineStop");
        }
    }
}
