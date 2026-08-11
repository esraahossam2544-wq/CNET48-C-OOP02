using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{

    public class StandardShipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
            public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
        
    
}
