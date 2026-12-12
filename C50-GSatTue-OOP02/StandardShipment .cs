using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSatTue_OOP02
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingCod) :base(trackingCod)
        {  

        }
        public StandardShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination): base( trackingCode, description,
             weight,  deliveryFee,
             destination)
        {   

        }



    }
}
