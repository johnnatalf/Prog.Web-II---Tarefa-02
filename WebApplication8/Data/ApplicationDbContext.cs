using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Projeto1_IF.Data
{
    // 1. Alterada a herança para IdentityDbContext<ApplicationUser>
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        // 2. Adicionado o DbSet explícito para expor o ApplicationUser ao modelo
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    }
}