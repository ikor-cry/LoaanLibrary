using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LoaanLibrary.Models
{
    public class User
    {
        public int UserId { get; set; }
        [MaxLength(100)]
        public string Login {  get; set; }
        [MaxLength(100)]

        public string Password { get; set; }
        [MaxLength(100)]

        public string Role { get; set; }
        [MaxLength(100)]

        public string IsActive { get; set; }
    }
}
