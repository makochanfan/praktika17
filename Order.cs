public class Order
{
    public int Id { get; set; }
    public decimal Total { get; set; }

    public override string ToString()
    {
        return $"Order {Id}: {Total:C}";
    }
}
