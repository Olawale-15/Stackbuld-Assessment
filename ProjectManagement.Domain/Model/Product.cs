namespace ProjectManagement.Domain.Model
{
    public class Product
    {
        public Product(string name, string description, decimal price, int sockQuantity)
        {
            Name = name;
            Description = description;
            Price = price;
            SockQuantity = sockQuantity;
 
        }

        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public int SockQuantity { get; set; }

        // concurrency token if you want optimistic concurrency in other flows
        public byte[] RowVersion { get; set; } = default!;
    }
}
