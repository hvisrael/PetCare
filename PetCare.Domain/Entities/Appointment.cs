using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public DateTime Date { get; set; }
        public string Reason { get; set; } = default!;
        public string Notes { get; set; } = default!;
        public int VeterinaryId { get; set; }
        // Navegación
        public Pet Pet { get; set; } = default!;
    }
}
