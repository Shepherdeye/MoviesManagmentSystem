using Microsoft.EntityFrameworkCore;

namespace Cinematic_Assets_Management.Models;

    [PrimaryKey(nameof(ApplicationUserId),nameof(MovieId))]
    public class Cart
    {
        public string ApplicationUserId { get; set; }
        public ApplicationUser? ApplicationUser { get; set; }
        public int MovieId { get; set; }
        public Movie? Movie { get; set; }
        public int Count { get; set; }

    }

