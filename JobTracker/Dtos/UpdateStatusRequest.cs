using System.ComponentModel.DataAnnotations;
using JobTracker.Models;

namespace JobTracker.Dtos;

// A tiny request used ONLY to move a card to another column on the board.
// When you drag a card from "Applied" to "Interview", the frontend sends just this.
public class UpdateStatusRequest
{
    // "ApplicationStatus?" (nullable) lets [Required] notice when it is missing.
    // A normal enum would silently become 0 (Wishlist) if the caller forgot it.
    [Required]
    public ApplicationStatus? Status { get; set; }
}