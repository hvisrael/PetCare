using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Domain.Entities
{
    public class Owner
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;

        // Navegación
        public ICollection<Pet> Pets { get; set; } = new List<Pet>();
    }
}
