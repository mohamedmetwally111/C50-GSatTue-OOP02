using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSatTue_OOP02
{
    internal class DeliveryCenter
    {
        public string CenterName { get; set; }
        private Shipment[] shimpents=new Shipment[20];
        public DeliveryCenter(string centername)
        {
            CenterName = centername;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shimpents.Length)
                    return shimpents[index];
                return default;
            }

            set
            {
                if (index >= 0 && index < shimpents.Length)
                    shimpents[index] = value;
            }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                for (int i = 0; i < shimpents.Length; i++)
                    if (shimpents[i] != null && shimpents[i].TrackingCode == trackingcode)
                        return shimpents[i];
                return default;
            }
        }

        public bool AddShipment(Shipment shimpent)
        {
            if (shimpent == null)
                return false;

            for (int i = 0; i < shimpents.Length; i++)
            {
                if (shimpents[i] == null)
                {
                    shimpents[i] = shimpent;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackincode)
        {
            for (int i = 0; i < shimpents.Length; i++)
            {
                if (shimpents[i] != null && shimpents[i].TrackingCode==trackincode)
                {
                    shimpents[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            for(int i=0; i < shimpents.Length;i++)
            {
                if (shimpents[i] != null)
                {
                    shimpents[i].PrintShipment();
                    Console.WriteLine("----------------");
                }
            }
        }

    }
}
