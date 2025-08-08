using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VidzyCodeFirst.EntityConfigurations
{
    public class VideoConfiguration : EntityTypeConfiguration<Video>
    {
        public VideoConfiguration()
        {
            // 1. Configure/Override table name (in this case, it does not apply any changes)
            // 2. Configure/Override primary key (in this case, it does not apply any changes)
            // 3. Configure/Override properties
            Property(v => v.Name)
                .IsRequired() // not null
                .HasMaxLength(255);

            Property(v => v.GenreId) // by convention, Genre is mapped to GenreId as foreign key, so we just need to configure it here
                .IsRequired(); // not null
        }
    }
}
