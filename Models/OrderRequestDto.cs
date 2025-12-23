namespace ECommerceOrdersApi.Models {
    public class OrderRequestDto {
        public DateTime OrderDate {
            get; set;
        }

        public List<ProductDto> Products { get; set; } = new();

        public decimal InvoicePrice {
            get; set;
        }
    }
}
