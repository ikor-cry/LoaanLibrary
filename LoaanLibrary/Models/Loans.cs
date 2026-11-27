using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LoaanLibrary.Models
{
    public class Loans
    {
        public int LoansId { get; set; }
        public int ReaderId { get; set; }
        public Reader? Reader { get; set; }
        public int BooksId { get; set; }
        public Books? Book { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; }
        [MaxLength(100)]

        public string Status { get; set; }
    }
}
