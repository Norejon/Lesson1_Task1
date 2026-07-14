public static class OrderMapper
{
    
    public static OrderDto ToDto(RawOrder raw) => new()
    {
        OrderId = raw.OrderId,
        CostumerName = raw.CustomerName??"",
        ProductIds = raw.ProductIds?.AsReadOnly() ?? Array.Empty<int>().AsReadOnly(),
        OrderStatus = Enum.Parse<OrderStatus>(raw.Status??""),
        CreatedAt= raw.CreatedAt
        
        
    };
    public static List<OrderDto> ToDtoList(List<RawOrder> raws)
    {
        List<OrderDto> orderDtos = new();
        foreach(RawOrder n in raws)
        {
            orderDtos.Add(ToDto(n));
        }
        return orderDtos;
    }
}