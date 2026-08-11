using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{
    internal class InternationalShipment
    {
        public class InternationalShipment : Shipment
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
                get { return base.EstimatedCost + CustomsFee; }
            }
            public virtual string GenerateCustomsReport()
            {
                return $"Customs Report - Country: {DestinationCountry}, Fee: {CustomsFee}";
            }
        }
    }
}
