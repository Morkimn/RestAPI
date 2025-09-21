using Microsoft.EntityFrameworkCore;

namespace pnppklast.Models
{
    [Keyless]
    public class BookStats
    {
        public int Read { get; set; }
        public int Unread { get; set; }
    }
}
