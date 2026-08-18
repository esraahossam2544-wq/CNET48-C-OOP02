using CNET48;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{
    internal class InternationalShipment
    {
        public class InternationalShipment : Shipment,ITrackable,IInsurable
        {
            private string destinationCountry;
            private decimal customsFee;

            public string DestinationCountry
            {
                get { return destinationCountry; }
                set
                {
                    if (string.IsNullOrWhiteSpace(value))
                        throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");
                    destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return customsFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("CustomsFee must be greater than or equal to 0.");
                    customsFee = value;
                }
            }

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            }
            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }
        }
    }
}
