using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccsessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddMachineStopReason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Db_TestDetail");

            migrationBuilder.DropTable(
                name: "Db_TestHeader");

            migrationBuilder.DropColumn(
                name: "DowntimeDuration",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "Equipment",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "PointofRupture",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "ReasonDisconnection",
                table: "Db_MachineStop");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Db_MachineStop",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EntrySource",
                table: "Db_MachineStop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MachineId",
                table: "Db_MachineStop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StopPointId",
                table: "Db_MachineStop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StopReasonId",
                table: "Db_MachineStop",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Db_MachineStopPoint",
                columns: table => new
                {
                    RecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PointName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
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
                    table.PrimaryKey("PK_Db_MachineStopPoint", x => x.RecId);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopPoint_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopPoint_Db_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Db_Department",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopPoint_Db_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Db_Shift",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Db_MachineStopReason",
                columns: table => new
                {
                    RecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReasonName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ReasonCategory = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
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
                    table.PrimaryKey("PK_Db_MachineStopReason", x => x.RecId);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopReason_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopReason_Db_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Db_Department",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_MachineStopReason_Db_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Db_Shift",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStop_StopPointId",
                table: "Db_MachineStop",
                column: "StopPointId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStop_StopReasonId",
                table: "Db_MachineStop",
                column: "StopReasonId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopPoint_AppUserId",
                table: "Db_MachineStopPoint",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopPoint_DepartmentId",
                table: "Db_MachineStopPoint",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopPoint_ShiftId",
                table: "Db_MachineStopPoint",
                column: "ShiftId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopReason_AppUserId",
                table: "Db_MachineStopReason",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopReason_DepartmentId",
                table: "Db_MachineStopReason",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_MachineStopReason_ShiftId",
                table: "Db_MachineStopReason",
                column: "ShiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopPoint_StopPointId",
                table: "Db_MachineStop",
                column: "StopPointId",
                principalTable: "Db_MachineStopPoint",
                principalColumn: "RecId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopReason_StopReasonId",
                table: "Db_MachineStop",
                column: "StopReasonId",
                principalTable: "Db_MachineStopReason",
                principalColumn: "RecId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopPoint_StopPointId",
                table: "Db_MachineStop");

            migrationBuilder.DropForeignKey(
                name: "FK_Db_MachineStop_Db_MachineStopReason_StopReasonId",
                table: "Db_MachineStop");

            migrationBuilder.DropTable(
                name: "Db_MachineStopPoint");

            migrationBuilder.DropTable(
                name: "Db_MachineStopReason");

            migrationBuilder.DropIndex(
                name: "IX_Db_MachineStop_StopPointId",
                table: "Db_MachineStop");

            migrationBuilder.DropIndex(
                name: "IX_Db_MachineStop_StopReasonId",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "EntrySource",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "MachineId",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "StopPointId",
                table: "Db_MachineStop");

            migrationBuilder.DropColumn(
                name: "StopReasonId",
                table: "Db_MachineStop");

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartTime",
                table: "Db_MachineStop",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<decimal>(
                name: "DowntimeDuration",
                table: "Db_MachineStop",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Equipment",
                table: "Db_MachineStop",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PointofRupture",
                table: "Db_MachineStop",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReasonDisconnection",
                table: "Db_MachineStop",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Db_TestHeader",
                columns: table => new
                {
                    RecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppUserId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    ShiftId = table.Column<int>(type: "int", nullable: true),
                    DeleteDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    InUse = table.Column<short>(type: "smallint", nullable: true),
                    InsertDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TestDepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Db_TestHeader", x => x.RecId);
                    table.ForeignKey(
                        name: "FK_Db_TestHeader_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_TestHeader_Db_Department_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Db_Department",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Db_TestHeader_Db_Shift_ShiftId",
                        column: x => x.ShiftId,
                        principalTable: "Db_Shift",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Db_TestDetail",
                columns: table => new
                {
                    RecId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TestHeaderId = table.Column<int>(type: "int", nullable: false),
                    ActualDifferentialSpeed = table.Column<int>(type: "int", nullable: true),
                    ActualTorque = table.Column<int>(type: "int", nullable: true),
                    BowlSpeed = table.Column<int>(type: "int", nullable: true),
                    BowlTorque = table.Column<int>(type: "int", nullable: true),
                    CakeDryMatterPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CentrateTSS = table.Column<int>(type: "int", nullable: true),
                    CentrateWeirLevel = table.Column<int>(type: "int", nullable: true),
                    DeletedBy = table.Column<int>(type: "int", nullable: true),
                    EnergyConsumption = table.Column<int>(type: "int", nullable: true),
                    EnergyConsumptionPerFeed = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InUse = table.Column<short>(type: "smallint", nullable: true),
                    InletDryMatterPercent = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    InletFlowRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PolyelectrolyteConcentration = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PolyelectrolyteConsumption = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PolyelectrolyteFlowRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    Vibration = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Db_TestDetail", x => x.RecId);
                    table.ForeignKey(
                        name: "FK_Db_TestDetail_Db_TestHeader_TestHeaderId",
                        column: x => x.TestHeaderId,
                        principalTable: "Db_TestHeader",
                        principalColumn: "RecId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Db_TestDetail_TestHeaderId",
                table: "Db_TestDetail",
                column: "TestHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_TestHeader_AppUserId",
                table: "Db_TestHeader",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_TestHeader_DepartmentId",
                table: "Db_TestHeader",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Db_TestHeader_ShiftId",
                table: "Db_TestHeader",
                column: "ShiftId");
        }
    }
}
