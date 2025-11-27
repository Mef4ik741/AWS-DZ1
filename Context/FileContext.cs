using DzAWS.Models;
using Microsoft.EntityFrameworkCore;

namespace DzAWS.Context;

public class FileContext : DbContext
{
    public FileContext(DbContextOptions<FileContext> options) : base(options)
    {
    }

    public DbSet<FileEntity> Files => Set<FileEntity>();
}