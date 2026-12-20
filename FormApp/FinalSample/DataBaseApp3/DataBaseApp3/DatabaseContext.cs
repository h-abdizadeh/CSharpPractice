using DataBaseApp3.Models;
using Microsoft.EntityFrameworkCore;

namespace DataBaseApp3;

public class DatabaseContext:DbContext
{
    //1 : model (table) list
    public DbSet<Person> Persons { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlite($"data source={AppContext.BaseDirectory}\\App3Data.db");
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        object[] person =
        {
            new Person { Id = 1, Name = "amir", Family = "asadi", Age = 18 }
        };

        modelBuilder.Entity<Person>().HasData(person);
    }

}
