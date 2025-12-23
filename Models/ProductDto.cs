namespace ECommerceOrdersApi.Models {
    public class ProductDto {
        public string ProductCode { get; set; } = string.Empty;
        public decimal PricePerUnit {
            get; set;
        }
        public int Quantity {
            get; set;
        }
    }
}
