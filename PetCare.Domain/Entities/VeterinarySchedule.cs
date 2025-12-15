using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Domain.Entities
{
    public class VeterinarySchedule
    {
      public int Id { get; set; }
        public int VeterinaryId { get; set; }
        public int DayOfWeek { get; set; }
        public TimeSpan OpenTime { get; set; }
        public TimeSpan CloseTime { get; set; }
        public  bool IsOpen { get; set; }
        public VeterinarySchedule() { }

    }
}
