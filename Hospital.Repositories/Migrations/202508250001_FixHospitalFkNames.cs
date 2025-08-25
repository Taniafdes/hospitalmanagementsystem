using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Repositories.Migrations
{
    public partial class FixHospitalFkNames : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Contacts: drop old shadow FK/Index/Column
            try { migrationBuilder.DropForeignKey(
                name: "FK_Contacts_HospitalInfos_HospitalInfosId",
                table: "Contacts"); } catch {}

            try { migrationBuilder.DropIndex(
                name: "IX_Contacts_HospitalInfosId",
                table: "Contacts"); } catch {}

            try { migrationBuilder.DropColumn(
                name: "HospitalInfosId",
                table: "Contacts"); } catch {}

            // Rooms: drop old shadow FK/Index/Column
            try { migrationBuilder.DropForeignKey(
                name: "FK_Rooms_HospitalInfos_HospitalInfosId",
                table: "Rooms"); } catch {}

            try { migrationBuilder.DropIndex(
                name: "IX_Rooms_HospitalInfosId",
                table: "Rooms"); } catch {}

            try { migrationBuilder.DropColumn(
                name: "HospitalInfosId",
                table: "Rooms"); } catch {}

            // Ensure proper FKs exist using HospitalId
            migrationBuilder.CreateIndex(
                name: "IX_Contacts_HospitalId",
                table: "Contacts",
                column: "HospitalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_HospitalInfos_HospitalId",
                table: "Contacts",
                column: "HospitalId",
                principalTable: "HospitalInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HospitalId",
                table: "Rooms",
                column: "HospitalId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_HospitalInfos_HospitalId",
                table: "Rooms",
                column: "HospitalId",
                principalTable: "HospitalInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove correct FKs
            try { migrationBuilder.DropForeignKey(
                name: "FK_Contacts_HospitalInfos_HospitalId",
                table: "Contacts"); } catch {}

            try { migrationBuilder.DropForeignKey(
                name: "FK_Rooms_HospitalInfos_HospitalId",
                table: "Rooms"); } catch {}

            try { migrationBuilder.DropIndex(
                name: "IX_Contacts_HospitalId",
                table: "Contacts"); } catch {}

            try { migrationBuilder.DropIndex(
                name: "IX_Rooms_HospitalId",
                table: "Rooms"); } catch {}

            // Recreate shadow column and FKs (not recommended, but for Down)
            migrationBuilder.AddColumn<int>(
                name: "HospitalInfosId",
                table: "Contacts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HospitalInfosId",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_HospitalInfosId",
                table: "Contacts",
                column: "HospitalInfosId");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_HospitalInfosId",
                table: "Rooms",
                column: "HospitalInfosId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_HospitalInfos_HospitalInfosId",
                table: "Contacts",
                column: "HospitalInfosId",
                principalTable: "HospitalInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_HospitalInfos_HospitalInfosId",
                table: "Rooms",
                column: "HospitalInfosId",
                principalTable: "HospitalInfos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
