using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Data
{
    public interface IOlapDbContext
    {
        DbSet<FatoPerfil> FatoPerfis { get; set; }
    }
}
