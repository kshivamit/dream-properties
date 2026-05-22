using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DreamProperties.Migrations
{
    /// <inheritdoc />
    public partial class AddInsertContactSP : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE PROCEDURE InsertContactMessage
                @name NVARCHAR(100),
                @phone NVARCHAR(20),
                @email NVARCHAR(100),
                @subject NVARCHAR(200),
                @message NVARCHAR(MAX)

                AS
                BEGIN

                INSERT INTO ContactMessage (Name, Phone, Email, Subject, Message)
                VALUES (@name, @phone, @email, @subject, @message)
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE InsertContactMessage");
        }
    }
}
