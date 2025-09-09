using System.ComponentModel.DataAnnotations;


public class RoleAssignmentRequest
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "RoleId must be a positive integer")]
        public int RoleId { get; set; }
    }