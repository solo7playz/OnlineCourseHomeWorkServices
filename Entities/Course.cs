using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Entities
{
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [MaxLength(255)]
        public string Title { get; set; }

        public string Description { get; set; }

        public int Duration { get; set; }

        public decimal Price { get; set; }

        public List<Teacher> Teachers { get; set; }

        public List<Review> Reviews { get; set; }
    }
}
