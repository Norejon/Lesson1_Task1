public class OrderDto
{
   public int OrderId{get; init;}
   public string CostumerName{  get;init; } ="";
   public IReadOnlyList<int> ProductIds{get;init;}= Array.Empty<int>();
   public OrderStatus OrderStatus{get; init;}
   public DateTime CreatedAt { get; init; }

}