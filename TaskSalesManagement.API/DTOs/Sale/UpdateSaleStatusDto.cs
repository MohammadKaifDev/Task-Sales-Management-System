// DTOs/Sale/UpdateSaleStatusDto.cs
// Small DTO used for PATCH /api/sales/{id}/status
// Only the Status field is sent - nothing else changes.

using System.ComponentModel.DataAnnotations;

namespace TaskSalesManagement.API.DTOs.Sale
{
    public class UpdateSaleStatusDto
    {
        [Required(ErrorMessage = "Status is required")]
        [RegularExpression(
            "^(Pending|Confirmed|Shipped|Delivered|Cancelled|Refunded)$",
            ErrorMessage = "Status must be: Pending, Confirmed, Shipped, Delivered, Cancelled, or Refunded")]
        public string Status { get; set; } = string.Empty;
    }
}