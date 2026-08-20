using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HotelManagementSystem.Domain.Entities
{
    public class Reservation
    {
        public int Id { get; set; }

        //  (Foreign Key to Room)
        public int RoomId { get; set; }
        public Room? Room { get; set; } // Navigation Property
        public string GuestName { get; set; } = string.Empty;
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        // Total amount = number of nights × room price per night
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Confirmed";

        //  (Foreign Key to User)
        public int CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; } // Navigation Property

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }


}
