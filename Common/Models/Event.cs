using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Common.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(100)]
        public string Venue { get; set; }

        [Required]
        [StringLength(100)]
        public string Category { get; set; }

        [Required]
        [StringLength(100)]
        public string Organiser { get; set; }

        [Required]
        [Column(TypeName = "decimal(10, 2)")]
        public decimal TicketPrice { get; set; }
        public int Capacity { get; set; }
        public string? ImagePath { get; set; }

        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}
