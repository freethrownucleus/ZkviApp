using System.ComponentModel.DataAnnotations;

namespace ZkviApp.Models
{
    public class Team
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; } = null!;
        public List<int> Points { get; set; } = Enumerable.Repeat(0, 14).ToList();

        public int TotalPoints => Points.Sum();


    }
}


