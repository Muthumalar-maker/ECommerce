
namespace ECommerce.Api.DTOs.Product;

public class ProductPagedResponseDto
{
    public List<ProductResponseDto> Products { get; set; }
        = new();

    public int TotalCount { get; set; }

    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalPages { get; set; }

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
