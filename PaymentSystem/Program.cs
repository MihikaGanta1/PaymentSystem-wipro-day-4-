using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderPaymentSystem
{
    // enum is a fixed set options that we can choose from for a variable
    enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }

    // struct is a container for related variables
    struct Location
    {
        public double Latitude;
        public double Longitude;

        public Location(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }
    }

    // interface is like a rule book that classes can follow
    interface Payment
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
        bool MakePayment(double amount);
    }

    // Credit Card Payment
    class CreditCardPayment : Payment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine("Processing Credit Card Payment...");
        }

        public void RefundPayment(double amount)
        {
            Console.WriteLine("Credit Card Refund Successful");
        }

        public bool MakePayment(double amount)
        {
            Console.WriteLine("Credit Card Payment Successful");
            return true;
        }
    }

    // Debit Card Payment
    class DebitCardPayment : Payment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine("Processing Debit Card Payment...");
        }

        public void RefundPayment(double amount)
        {
            Console.WriteLine("Debit Card Refund Successful");
        }

        public bool MakePayment(double amount)
        {
            Console.WriteLine("Debit Card Payment Successful");
            return true;
        }
    }

    // Step 4: Order Class
    class Order
    {
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }
        public Location ShippingLocation { get; set; }
        public Payment PaymentMethod { get; set; }

        public void PlaceOrder(double amount)
        {
            Status = OrderStatus.Processing;
            Console.WriteLine("Order Status: " + Status);

            PaymentMethod.ProcessPayment(amount);

            if (PaymentMethod.MakePayment(amount))
            {
                Status = OrderStatus.Shipped;
                Console.WriteLine("Order Status: " + Status);
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Read Order Id
            Console.Write("Enter Order ID:");
            int orderId = Convert.ToInt32(Console.ReadLine());

            // Read Location
            Console.Write("Enter Latitude:");
            double latitude = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter Longitude:");
            double longitude = Convert.ToDouble(Console.ReadLine());

            Location location = new Location(latitude, longitude);

            // Read Payment Amount
            Console.Write("Enter Payment Amount:");
            double amount = Convert.ToDouble(Console.ReadLine());

            // Choose Payment Method
            Console.Write("Select Payment Method (1 - Credit Card, 2 - Debit Card):");
            int choice = Convert.ToInt32(Console.ReadLine());

            Payment paymentMethod;

            if (choice == 1)
                paymentMethod = new CreditCardPayment();
            else
                paymentMethod = new DebitCardPayment();

            // Create Order Object
            Order order = new Order
            {
                OrderId = orderId,
                Status = OrderStatus.Pending,
                ShippingLocation = location,
                PaymentMethod = paymentMethod
            };

            // Place Order
            order.PlaceOrder(amount);
        }
    }
}

