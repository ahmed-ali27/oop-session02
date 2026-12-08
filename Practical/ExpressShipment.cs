using System;
using System.Collections.Generic;
using System.Text;

namespace OopS1.Practical
{
    internal class ExpressShipment :Shipment
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
                 this.ExtraFee = extraFee;   

        }
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }
    }
}
