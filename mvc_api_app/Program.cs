using Microsoft.EntityFrameworkCore;

namespace mvc_api_app
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            builder.Services.AddDbContext<StudentsContext>(options =>
                options.UseSqlServer(connectionString));

            builder.Services.AddScoped<IStudentsService, StudentsService>();
             
            builder.Services.AddControllers();

            var app = builder.Build();
            app.MapControllers();
            app.Run();
        }
    }
}
