using System.ServiceModel;
using System.Collections.Generic;
using SOAPPRODUCEWEBSERVICE.Order_Service;

    
        [ServiceContract]
        public interface IOrderService
        {
            [OperationContract]
            Order PlaceOrder(string productName, double price);

            [OperationContract]
   
    List<Order> GetAllOrders();
}
    
