using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace LoaanLibrary.Models
{
    public class Reader
    {
        public int ReaderId { get; set; }
        [MaxLength(100)]
        public string FullName { get; set; }
        [MaxLength(100)]
        public string PhoneNumber { get; set; }
        [MaxLength(100)]
        public string Email {  get; set; }
        public DateOnly RegDate { get; set; }
        [JsonIgnore]
        public ICollection<Loans> Loanss { get; set; }
    }
}
