using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MentorMatch.Data.Migrations
{
    /// <inheritdoc />
    public partial class MigrationExamen : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EtudiantsMentors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nom = table.Column<string>(type: "TEXT", nullable: false),
                    Prenom = table.Column<string>(type: "TEXT", nullable: false),
                    Session = table.Column<int>(type: "INTEGER", nullable: false),
                    Specialite = table.Column<int>(type: "INTEGER", nullable: false),
                    CompetencePrincipale = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EtudiantsMentors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DemandesMentorat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titre = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    NumeroEtudiant = table.Column<string>(type: "TEXT", nullable: false),
                    Domaine = table.Column<int>(type: "INTEGER", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EtudiantMentorId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandesMentorat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandesMentorat_EtudiantsMentors_EtudiantMentorId",
                        column: x => x.EtudiantMentorId,
                        principalTable: "EtudiantsMentors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DemandesMentorat_EtudiantMentorId",
                table: "DemandesMentorat",
                column: "EtudiantMentorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DemandesMentorat");

            migrationBuilder.DropTable(
                name: "EtudiantsMentors");
        }
    }
}
