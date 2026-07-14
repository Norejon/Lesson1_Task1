//3
// var products = ProductMapper.ToDtoList(rawProducts);
// var orders = OrderMapper.ToDtoList(rawOrders);

// var avaibleProducts = products.Where(p => p.IsAvailable).OrderBy(p => p.Price).ToList();
// var productsCategory = products.Where(p => p.Category == "Electronics" && p.Price < 500).ToList();
// var productsAvg = products.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.Average(p => p.Price)).ToList();
// var productMax = products.GroupBy(p => p.Category).ToDictionary(g => g.Key, g => g.MaxBy(p => p.Price)).ToList();
// var unaviableProducts = products.Where(p => p.IsAvailable == false).Count();

// var shippedOrders = orders.Where(o => o.OrderStatus == OrderStatus.Shipped).OrderBy(o => o.CreatedAt).ToList();
// var everyStatusOrders = orders.GroupBy(o => o.OrderStatus).ToDictionary(g => g.Key, g => g.Count());
// var orderWithProductId = orders.Where(o => o.ProductIds.Contains(1));
// var costumerIdWithCanceled = orders.Where(o => o.OrderStatus == OrderStatus.Cancelled).Select(o => o.CostumerName).Distinct().ToList();

// //4.a
// var everyShippedClientNameAndSum = orders.Where(o => o.OrderStatus == OrderStatus.Shipped).Select(o => new
// {
//     o.CostumerName,
//     TotalSum = o.ProductIds.Sum(id => products.First(p => p.Id == id).Price)
// });

//4.b
//var clientsNeverCancelledOrder = orders.GroupBy(o => o.CostumerName).Where(g => !g.Any(o => o.OrderStatus == OrderStatus.Cancelled)).Select(g => g.Key);

//4.c
// Різниця між Select і SelectMany  полягає в тому що ми хочемо отримати, якщо михочемо отримати обєкт один до одного то беремо Select. 
// а якщо нам потрібні всі елементи списку поля то беремо SelectMany.
// Наприклад суму замовлення клієнта. Для цього ми використовуємо Select.
// Якщо б ми хотіли отримати всі айді замовлень клієнта, яких є багато ,то ми б використали SelectMany
