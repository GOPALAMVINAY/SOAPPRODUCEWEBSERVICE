namespace SOAPPRODUCEWEBSERVICE.Order_Service
{
    public class OrderServiceimpl : IOrderService
    {
        private static List<Order> orders = new List<Order>();
        private static int count = 1;

        public Order PlaceOrder(string productName, double price)
        {
            var order = new Order
            {
                Id = count++,
                ProductName = productName,
                Price = price
            };

            orders.Add(order);
            return order;
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }
    }
}
