using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PersonalProfileApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProfileImagePath : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Specialty = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    ProfileImagePath = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FirstName", "LastName", "ProfileImagePath", "Specialty" },
                values: new object[,]
                {
                    { 1, "Aigerim", "Sarsen", null, "Computer Science" },
                    { 2, "Dias", "Nurlan", null, "Software Engineering" },
                    { 3, "Madina", "Omarova", null, "Information Systems" },
                    { 4, "Alikhan", "Bekov", null, "Cybersecurity" },
                    { 5, "Dana", "Kassym", null, "Data Science" },
                    { 6, "Arman", "Tulegen", null, "Computer Science" },
                    { 7, "Aruzhan", "Murat", null, "Software Engineering" },
                    { 8, "Nursultan", "Aliyev", null, "Information Systems" },
                    { 9, "Kamila", "Ilyas", null, "Cybersecurity" },
                    { 10, "Erlan", "Zhaksy", null, "Data Science" },
                    { 11, "Amina", "Serik", null, "Computer Science" },
                    { 12, "Miras", "Adil", null, "Software Engineering" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
