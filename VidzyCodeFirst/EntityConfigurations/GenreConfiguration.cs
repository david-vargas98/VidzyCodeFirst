using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VidzyCodeFirst.EntityConfigurations
{
    public class GenreConfiguration : EntityTypeConfiguration<Genre>
    {
        public GenreConfiguration()
        {
            // 1. Configure/Override table name (in this case, it does not apply any changes)
            // 2. Configure/Override primary key (in this case, it does not apply any changes)
            // 3. Configure/Override properties
            Property(g => g.Name)
                .IsRequired() // not null
                .HasMaxLength(255);
        }
    }
}
