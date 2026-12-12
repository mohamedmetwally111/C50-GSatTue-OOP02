using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSatTue_OOP02
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        { 
            get
            {
                return extraFee;
            }    
            set
            {
                if(value>=0)
                    extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public ExpressShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination,decimal extraFee) : base(trackingCode, description,
             weight, deliveryFee,
             destination)
        {
            ExtraFee = extraFee;
        }

    }
}
