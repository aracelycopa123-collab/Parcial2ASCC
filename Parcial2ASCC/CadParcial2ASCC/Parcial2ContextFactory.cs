using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadParcial2ASCC
{
    public class Parcial2ContextFactory : IDesignTimeDbContextFactory<Parcial2Context>
    {
        public Parcial2Context CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<Parcial2Context>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=Parcial2ASCC;Trusted_Connection=True;MultipleActiveResultSets=true");

            return new Parcial2Context(optionsBuilder.Options);
        }
    }

}
