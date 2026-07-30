using CustomWorkFlow.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomWorkFlow.Data;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public DbSet<RequestType> RequestTypes { get; set; }
}