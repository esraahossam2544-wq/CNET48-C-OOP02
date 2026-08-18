using CNET48;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment06
{
    public class DeliveryCenter
    {
        namespace Assignment06
    {
        public class DeliveryCenter
        {
            private string centerName;
            private Shipment[] shipments;

            public string CenterName
            {
                get { return centerName; }
                set { centerName = value; }
            }

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
            }

            // Integer indexer: get/set a shipment by position
            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= shipments.Length)
                        return null;
                    return shipments[index];
                }
                set
                {
                    if (index >= 0 && index < shipments.Length)
                        shipments[index] = value;
                }
            }

            // String indexer: get shipment by tracking code
            public Shipment this[string trackingCode]
            {
                get
                {
                    foreach (Shipment s in shipments)
                    {
                        if (s != null && s.TrackingCode == trackingCode)
                            return s;
                    }
                    return null;
                }
            }

            // AddShipment: adds to first empty position, returns true/false
            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
                return false; // center is full
            }

            // RemoveShipment: finds by tracking code, removes if found
            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false;
            }

            // PrintAllShipments: prints all stored shipments
            public void PrintAllShipments()
            {
                foreach (Shipment s in shipments)
                {
                    if (s != null)
                        s.PrintShipment();
                }
            }
            public void PrintTrackingStatuses()
            {
                Console.WriteLine("\n--- Tracking Statuses ---");
                foreach (var item in shipments)
                {
                    if (item is ITrackable trackable)
                    {
                        Console.WriteLine(trackable.GetTrackingStatus());
                    }
                }
            }
        }
    }
}
}
