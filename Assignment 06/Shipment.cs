using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_06
{
    internal struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;


        public string TrackingCode
        {
            get { return _trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }
        public string Description
        {
            get => _description;
            set { if (!string.IsNullOrEmpty(value)) _description = value; }
        }
        public double Weight
        {
            get => _weight;
            set { if (value > 0) _weight = value; }
        }
        public decimal DeliveryFee
        {
            get => _deliveryFee;
             set { if (value >= 0) _deliveryFee = value; }
        }
        public DeliveryAddress Destination { get; set; }
       
        
        public decimal EstimatedCost()
        {
            return DeliveryFee + ((decimal)Weight * 5);
        }

        //public Shipment() 
        //{
        //    _trackingCode = TrackingCode;
        //    _description = "Unknown";
        //    _weight = 1.0;
        //    _deliveryFee = 50m;
        //    Destination = default;
        //}

        public Shipment(string trackingCode) : this()
        {
            _trackingCode = trackingCode;
        }


        //public Shipment(string trackingCode,string description , double weight , decimal deliveryFee , DeliveryAddress destination )
        //{
        //    _trackingCode = trackingCode;
        //    _description = description;
        //    _weight = weight;
        //    _deliveryFee = deliveryFee;
        //    Destination = destination;
        //}


        //public Shipment(string description = "UnKnown", double weight = 1, decimal deliveryFee = 50, DeliveryAddress destination = default)
        //{
        //    _description = description;
        //    _weight = weight;
        //    _deliveryFee = deliveryFee;
        //    Destination = destination;
        //}


        public override string ToString()
        {
            return $"Tracking Code: {TrackingCode}, Description: {Description}, Weight: {Weight} KG , Delivery Fee: {DeliveryFee} EGP, Destination: {Destination.GetFullAddress()}";
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }
    }
}
