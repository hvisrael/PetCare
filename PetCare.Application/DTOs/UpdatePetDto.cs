using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.DTOs
{
    public class UpdatePetDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Species { get; set; } = default!;
        public string Breed { get; set; } = default!;
        public DateTime BirthDate { get; set; }

        public int OwnerId { get; set; }
        public string OwnerName { get; set; } = default!;
    }
}
