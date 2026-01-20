using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cloudFinal.Models
{
    public class Room
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }      
        public int PricePerNight { get; set; }
        public int Rating { get; set; }
    }
}
