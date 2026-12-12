using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C50_GSatTue_OOP02
{
    internal class InternationalShipment:Shipment
    {
        private string destinationcountry;

        public string DestinationCountry
        {
			get 
            {
                return destinationcountry;
            }
			set 
            {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    destinationcountry = value;
                }
            }
		}

        private decimal customsfee;

        public decimal CustomsFee
        {
            get
            {
                return customsfee;
            }
            set
            {
                if (value>=0)
                {
                    customsfee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public InternationalShipment(string trackingCode, string description,
            decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry,
            decimal customsFee) : base(trackingCode, description,
             weight, deliveryFee,
             destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
    }
}
