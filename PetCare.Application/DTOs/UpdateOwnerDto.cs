using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.DTOs
{
    public class UpdateOwnerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
