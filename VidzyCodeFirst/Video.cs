using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VidzyCodeFirst
{
    // In C#, enums uses int by default, so we change it to byte so that we can store it into the DB as tinyint
    public enum Classification : Byte
    {
        Silver = 1,
        Gold = 2,
        Platinum = 3
    }

    public class Video
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime ReleaseDate { get; set; }
        public Genre Genre { get; set; }
        public int GenreId { get; set; }
        public Classification Classification { get; set; }
        public ICollection<Tag> Tags { get; set; }
        public Video()
        {
            Tags = new HashSet<Tag>();
        }
    }
}
