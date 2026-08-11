using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

    namespace Assignment06
    {
        public class ExpressShipment : Shipment
        {
            private decimal extraFee;

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value < 0)
                        throw new ArgumentException("ExtraFee must be greater than or equal to 0.");
                    extraFee = value;
                }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public override decimal EstimatedCost
            {
                get { return base.EstimatedCost + ExtraFee; }
            }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"DestinationCountry:{DestinationCountry");
            Console.WriteLine($"Custom fee:{CustomsFee":{CustomFee});
         }
           
        
        }
    }
}
    }
}
