using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace api.Models
{
    public class Comment
    {
        // Primary key for the Comment entity
        public int Id { get; set; }
        // Title of the comment
        public string Title { get; set; } = string.Empty;
        // Content of the comment
        public string Content { get; set; } = string.Empty;
        // Timestamp for when the comment was created
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        // Foreign key to the Stock entity
        public int? StockId { get; set; }
        // Navigation property to the Stock entity
        public Stock? Stock { get; set; }
    }
}