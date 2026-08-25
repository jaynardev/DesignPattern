namespace Structural_Bridge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Welcome to Structural Design Pattern.");
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine("The Bridge design pattern decouples an abstraction from its implementation so that the two can vary independently");
            Console.WriteLine("=> Bridge Pattern");
            Console.ResetColor();

            IPaymentGateway creditCardPayment = new CreditCardPayment();
            FlightBooking booking = new FlightBooking(creditCardPayment);
            booking.Book("Flight from New York to London");


            IPaymentGateway paypalPayment = new PayPalPayment();
            HotelBooking hotelBooking = new HotelBooking(paypalPayment);
            hotelBooking.Book("Hotel in London");

            Console.WriteLine("\n Thank You. :)");
            Console.WriteLine("Press any key to exit.");
            Console.ReadLine();
        }
    }
}
