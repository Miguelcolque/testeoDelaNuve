using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eliminar2.entidades;

namespace eliminar2.Data
{
    public class eliminar2Context : DbContext
    {
        public eliminar2Context (DbContextOptions<eliminar2Context> options)
            : base(options)
        {
        }

        public DbSet<eliminar2.entidades.usuasrio> usuasrio { get; set; } = default!;
    }
}
