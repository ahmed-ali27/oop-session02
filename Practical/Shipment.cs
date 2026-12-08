using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace OopS1.Practical
{
    internal class Shipment
    {
        string trackingCode;
        string description;
        decimal weight;
        decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }



        public string TrackingCode {
            get { return trackingCode; 
            
             }
            
            private set {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.trackingCode = value;
                }


            } }    
        
        public string Description
        {

            get
            {
                return description;

            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    this.description = value;
                }
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                {
                    this.weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
           private set
            {
                if (value > 0)
                {
                    this.deliveryFee = value;
                }
            }
        }

        public virtual decimal EstimatedCost
        {
            get
            {
                return deliveryFee + (weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            this.description = "unKnown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = new DeliveryAddress("unKnown", "unKnown", 0);

        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee>0)
            {
                DeliveryFee = newFee;
            }

        }

        public void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"DeliveryFee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        }
   
    }
    
}
