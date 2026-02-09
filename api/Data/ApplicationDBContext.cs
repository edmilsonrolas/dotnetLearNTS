using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    /* * This class is intended to represent the database context for the application.
     * It will be used to manage the connection to the database and to perform CRUD operations on the entities defined in the application, such as Stock and Comment.
     * The ApplicationDBContext class will typically inherit from a base class provided by an ORM (Object-Relational Mapping) framework, such as Entity Framework Core, to facilitate database interactions.
     * In a complete implementation, this class would include DbSet properties for each entity type (e.g., DbSet<Stock> Stocks and DbSet<Comment> Comments) and override methods for configuring the model and database connection.
     */
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) 
        : base(dbContextOptions)
        {
            
        }

        // DbSet properties for the Stock and Comment entities to enable CRUD operations on these entities through the database context.
        public DbSet<Stock> Stocks { get; set; }    // DbSet for the Stock entity, allowing for querying and saving instances of Stock in the database.
        public DbSet<Comment> Comments { get; set; }    // DbSet for the Comment entity, allowing for querying and saving instances of Comment in the database.
    }
}