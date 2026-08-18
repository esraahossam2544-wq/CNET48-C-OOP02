using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{
    internal class PriorityInternationalShipment
    {
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            {
            }

            public sealed override string GenerateCustomsReport()
            {
                return $"[PRIORITY] Customs Report - Country: {DestinationCountry}, Fee: {CustomsFee}";
            }
        }
    }
}
