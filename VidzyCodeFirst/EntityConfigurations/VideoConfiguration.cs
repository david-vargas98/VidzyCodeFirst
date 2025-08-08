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
            
            // 4. Configure/Override relationships
            HasRequired(v => v.Genre) // Video must have a Genre
                .WithMany(g => g.Videos) // Genre can have many Videos
                .HasForeignKey(v => v.GenreId); // Foreign key in Video table is GenreId

            HasMany(v => v.Tags)
                .WithMany(t => t.Videos)
                .Map(m =>
                {
                    m.ToTable("VideoTags");
                    m.MapLeftKey("VideoId");
                    m.MapRightKey("TagId");
                });
        }
    }
}
