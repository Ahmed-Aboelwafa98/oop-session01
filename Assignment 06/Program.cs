namespace Assignment_06
{
    internal class Program
    {
        public static string DeliveryFee { get; private set; }

        static void Main(string[] args)
        {
            #region Q01
            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //it strackt so when it copy it will copy the reference(same varyables) to the same object in memory and if i want to change any thing in the copy referense in dosent change in the first refrens
            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //Customer variable is a class and when i copy it carry the same refrens and any change will be change in both of them
            #endregion
            #region Q02
            //a) a) Identify at least three problems with this design from an encapsulation perspective.
            //1- any one can see it 
            //2- any one can change in its value
            //3- cannt control 
            //4- cannt validate the value

            //b) b) How can private fields and public properties improve this design?
            //make the fields private and create public properties to get an set the value and make control validation
            #endregion
            #region Q03
            //1. Create a DeliveryAddress struct with://Part02
            //DeliveryAddress deliveryAddress = new DeliveryAddress("City", "Street", 123);
            //Console.WriteLine(deliveryAddress.GetFullAddress());
            #endregion
            #region Q part0201

            //-• The first constructor receives only trackingCode.
            //-• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
            //-default destination.

            //Shipment s = new Shipment("123456789");
            //Console.WriteLine(s);
            //Console.WriteLine("#################################################");
            //Shipment s = new Shipment();
            //Console.WriteLine(s);

            #endregion
            #region Q part0202
            // -The second constructor receives trackingCode, description, weight, deliveryFee, and destination
            //Shipment s = new Shipment("12334", "Description", 33, 8, new DeliveryAddress("dd", "Street", 123));
            //Console.WriteLine(s);
            //Shipment s = new Shipment("11");
            //Console.WriteLine(s);
            #endregion
            #region Q part03
            // -Add the following methods to Shipment:
            //-• UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
            //-• PrintShipment(): prints all shipment information, including the estimated cost.

            //Shipment s = new Shipment();
            //s.PrintShipment();

            #endregion
            #region Q06
            DeliveryCenter center = new DeliveryCenter();
            for (int i = 0; i <= 2; i++)
            {
                Console.WriteLine($"Enter your shipment {i + 1} data ");
                Console.Write("Enter TrackCode : ");
                string trackCode = Console.ReadLine();

                Console.Write("Enter Description : ");
                string description = Console.ReadLine();

                Console.Write("Enter Weight : ");
                
                double.TryParse(Console.ReadLine(), out double weight);

                Console.Write("Enter DeliveryFee : ");
                decimal.TryParse(Console.ReadLine(), out decimal fee);

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Building Number: ");
                int.TryParse(Console.ReadLine(),out int buildingNumber);

                Shipment shipment = new Shipment(trackCode);

                shipment.Description = description;
                shipment.Weight = weight;
                shipment.DeliveryFee = fee;
                shipment.Destination = new DeliveryAddress(city, street, buildingNumber);

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment added successfully.");
                else
                    Console.WriteLine("Failed to add shipment.");
                Console.WriteLine("############################################");
                Shipment s = center[i];
                Console.WriteLine($"Your order is :{s}");

                //Console.WriteLine(s);
            }
          

            #endregion
        }
                

            }


        }

    


