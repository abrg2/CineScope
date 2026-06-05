using System.ComponentModel.DataAnnotations;

namespace CineScope.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string? Genre { get; set; }

        [Display(Name = "Release Year")]
        public int? ReleaseYear { get; set; }

        [Range(0, 10)]
        //[DisplayFormat(DataFormatString = "{0:0.##}", ApplyFormatInEditMode = true)]
        public decimal? Rating { get; set; } // Admin rating

        public string? Duration { get; set; } // or int=seconds?

        [Display(Name = "Poster URL")]
        public string? PosterUrl { get; set; }

        public string? Description { get; set; }


        // Navigation properties
        public ICollection<ReviewModel> Reviews { get; set; } = new List<ReviewModel>();
        public ICollection<FavoriteModel> Favorites { get; set; } = new List<FavoriteModel>();
    }
}
