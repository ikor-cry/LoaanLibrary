using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Json.Serialization;

namespace LoaanLibrary.Models
{
    public class Books
    {
        public int BooksId { get; set; }
        [MaxLength(200)]
        public string Title { get; set; }
        [MaxLength(200)]
        public string Author { get; set; }
        [MaxLength(200)]
        public string Genre { get; set; }
        public int PublishYear { get; set; }
        public int PageCount { get; set; }
        [MaxLength(500)]
        public string Description { get; set; }

        [JsonIgnore]
        public ICollection<Loans> Loanss { get; set; }
    }
}
