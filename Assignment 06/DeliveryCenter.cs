using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_06
{


    internal struct DeliveryCenter
    {
        private const int Capacity = 10;
        private Shipment[] _shipments;
        private Shipment[] Items
        {
            get
            {
                if (_shipments == null)
                    _shipments = new Shipment[Capacity];
                return _shipments;
            }
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= Capacity)
                    return default;
                return Items[index];
            }
            set
            {
                if (index < 0 || index >= Capacity)
                    return;
                Items[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment s in Items)
                {
                    if (s.TrackingCode != null && s.TrackingCode == trackingCode)
                        return s;
                }
                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (Items[i].TrackingCode == null)
                {
                    Items[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }
}

