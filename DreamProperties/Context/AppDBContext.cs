using DreamProperties.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DreamProperties.Context
{
    public class AppDBContext : DbContext
    {
        public DbSet<ContactMessage> ContactMessage { get; set; }

        public DbSet<User> Users { get; set; }

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        { }

        //Create message for stored procedure calling

        //public async Task SaveContactMessageAsync(string name, string phone, string email, string subject, string message)
        //{
        //    var parameters = new SqlParameter[]
        //    {
        //        new SqlParameter("@name", name ?? (object)DBNull.Value),
        //        new SqlParameter("@phone", phone ?? (object)DBNull.Value),
        //        new SqlParameter("@email", email ?? (object)DBNull.Value),
        //        new SqlParameter("@subject", subject ?? (object)DBNull.Value),
        //        new SqlParameter("@message", message ?? (object)DBNull.Value),
        //    };

        //    await Database.ExecuteSqlRawAsync("EXEC InsertContactMessage @name, @phone, @email, @subject, @message", parameters);

        //}

    }
}
