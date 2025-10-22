using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Centea_Laura_Labb2.Models;

namespace Centea_Laura_Labb2.Data
{
    public class Centea_Laura_Labb2Context : DbContext
    {
        public Centea_Laura_Labb2Context (DbContextOptions<Centea_Laura_Labb2Context> options)
            : base(options)
        {
        }

        public DbSet<Centea_Laura_Labb2.Models.Book> Book { get; set; } = default!;
    }
}
