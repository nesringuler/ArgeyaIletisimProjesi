using ArgeyaletisimProjesi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ArgeyaletisimProjesi.data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<IletisimFormu> IletisimFormlari => Set<IletisimFormu>();
}

