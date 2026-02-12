using System.ComponentModel.DataAnnotations;

namespace OrderService.Application.DTOs.Cancellation
{
    public class UpdateCancellationItemDTO
    {
        [Required]
        public Guid CancellationItemId { get; set; }

        [Required]
        public Guid OrderItemId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cancelled quantity must be at least 1.")]
        public int Quantity { get; set; }
    }
}
