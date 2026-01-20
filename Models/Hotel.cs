using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace cloudFinal.Models
{
    public class Hotel
    {
        public string id { get; set; }              // מזהה ייחודי
        public string HotelName { get; set; }        // שם המלון
        public string ManagerName { get; set; }      // שם מנהל המלון
        public double Stars { get; set; }               // דירוג כוכבים
        public bool HasPool { get; set; }
        public int YearsActive { get; set; }
        public Address[] Addresses { get; set; }     // כתובות של כל הסניפים
        public Room[] Rooms { get; set; }             // חדרים
        public Employee[] Employees { get; set; }   //עובדי המלון
    }
}
