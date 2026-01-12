using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Hospital.Models
{
    public class ReceptionTime
    {
        [JsonPropertyName("timeSlots")]
        public Dictionary<string, bool> TimeSlots { get; set; } = new Dictionary<string, bool>
        {
            {"09:00-11:00", false},
            {"12:00-14:00", false},
            {"15:00-17:00", false}
        };

        [JsonPropertyName("reservedBy")]
        public Dictionary<string, string> ReservedBy { get; set; } = new Dictionary<string, string>();

        public void ReserveTime(string timeSlot, string userEmail)
        {
            if (TimeSlots.ContainsKey(timeSlot))
            {
                TimeSlots[timeSlot] = true;
                ReservedBy[timeSlot] = userEmail;
            }
        }

        public void CancelReservation(string timeSlot)
        {
            if (TimeSlots.ContainsKey(timeSlot))
            {
                TimeSlots[timeSlot] = false;
                ReservedBy.Remove(timeSlot);
            }
        }

        public bool IsTimeSlotAvailable(string timeSlot)
        {
            return TimeSlots.ContainsKey(timeSlot) && !TimeSlots[timeSlot];
        }

        public string GetDisplayText(string timeSlot)
        {
            if (TimeSlots.ContainsKey(timeSlot))
            {
                if (TimeSlots[timeSlot])
                {
                    return $"{timeSlot} - REZERV OLUNUB !";
                }
                else
                {
                    return $"{timeSlot} - Rezerv Et";
                }
            }
            return timeSlot;
        }
    }
}