using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Domain.Entities
{
    public class Pet
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Species { get; set; } = default!;   // Dog, Cat, etc.
        public string Breed { get; set; } = default!;
        public DateTime BirthDate { get; set; }
        public int OwnerId { get; set; }

        //// Navegación
        public Owner Owner { get; set; } = default!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    }
}
