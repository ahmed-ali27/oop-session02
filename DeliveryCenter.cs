using OopS1.Practical;
using System;
using System.Collections.Generic;
using System.Text;

namespace OopS1
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[20];//اقصي حاجه 20

        public string CenterName { get; private set; }//عشان الاسم ميتغيرش من برا الClass

        #region CTOR 
        public DeliveryCenter(string name)
        {
            this.CenterName = name;
        }
        #endregion

        #region Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= shipments.Length)
                    return default!;

                return shipments[index];
            }
            set
            {
                if (index < 0 || index >= shipments.Length)
                    return;

                shipments[index] = value;
            }

        }

        #endregion

        #region IndexerWithTrackingCode
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && trackingCode == shipments[i].TrackingCode)
                    {
                        return shipments[i];
                    }
                }
                return null!;
            }
           
            
        }

        #endregion

        #region AddShipment
        /// <summary>
        /// 
        /// </summary>
        /// <param name="shipment"></param>
        /// <returns></returns>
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
            return false;
        }

        #endregion

        #region RemoveShipment
        /// <summary>
        /// 
        /// </summary>
        /// <param name="trackingCode"></param>
        /// <returns></returns>
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && trackingCode == shipments[i].TrackingCode)
                {
                    shipments[i] = default;
                    return true;
                }


            }
            return false;
        }
        #endregion

        #region PrintShipment
  
        public void PrintAllShipments()
        {
            foreach (var item in shipments)
            {
                if (item != null)
                {
                    item.PrintShipment();
                }
            }
        }
        #endregion

    }
}
