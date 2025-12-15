using System;
using System.Collections.Generic;
using System.Text;

namespace PetCare.Application.DTOs
{
    public class CreateOwnerDto
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
