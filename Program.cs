using OopS1;
using OopS1.Practical;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OopS1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 (a)
            //DeliveryAddress address1 = new DeliveryAddress();
            //DeliveryAddress address2 = new DeliveryAddress();

            //address2 = address1;
            //address2.City = "Egypt";
            //Console.WriteLine(address2);//output: City: Egypt, Street:
            //Console.WriteLine(address1);//output: City: , Street:
            //el struct by deafult is value type so when we assign address1 to address2 it will create a copy of address1 and assign it to address2 so when we change the city of address2 it will not affect the city of address1 because they are two different objects in memory.

            #endregion
            #region Q1 (b)
            //Customer customer1 = new Customer();
            //Customer customer2 = new Customer();

            //customer1 = customer2;
            //customer2.Name = "Ahmed";
            //Console.WriteLine(customer2.Name);//output: Ahmed
            //Console.WriteLine(customer1.Name);//output: Ahmed
            //the class by deafault is reference type so when we assign customer2 to customer1 it will create a reference of customer2 and assign it to customer1 so when we change the name of customer2 it will affect the name of customer1 because they are two references to the same object in memory.


            #endregion
            #region Practical Q1
            //DeliveryAddress delivery1 =new DeliveryAddress("Cairo", "Tahrir", 10);
            //DeliveryAddress delivery2 = delivery1;
            //delivery2 = new DeliveryAddress("Alex", "Elgomhoria", 20);

            //Console.WriteLine(delivery1.GetFullAddress());//output: City: Cairo, Street: Tahrir, Building Number: 10
            //Console.WriteLine(delivery2.GetFullAddress()); //output: City: Alex, Street: Elgomhoria, Building Number: 20


            #endregion
            #region Practical Q2
            //Shipment shipment = new("data","lapTop",5,100,delivery1);
            //shipment.PrintShipment();
            // RESULT OUT PUT       
            //        TrackingCode: data
            //Description: lapTop
            //Weight: 5
            //DeliveryFee: 100
            //Destination: City: Cairo, Street: Tahrir, Building Number: 10
            //EstimatedCost: 125

            #endregion

            #region OOP Assignment02

            #region Class and a Struct Q1

            // What's the difference between a Class and a Struct?

            // Class:
            // 1- It is a Reference Type.
            // When we create two variables and assign one to the other,
            // both variables refer to the same object in the Heap.
            // So, if we modify the object using one variable,
            // the changes will be visible through the other variable.

            // Struct:
            // 1- It is a Value Type.
            // When we create two variables and assign one to the other,
            // a copy of the value is created.
            // Each variable has its own independent copy.
            // So, if we modify one variable, the other will not be affected.

            #endregion
            #region Class and a Struct Q1

            // Why are classes more suitable than structs for large applications?

            // 1- Classes support Inheritance, which allows us to reuse code
            // and avoid repeating the same code in multiple classes.

            // 2- Classes are Reference Types, so assigning an object to another
            // variable copies the reference instead of copying the entire object.

            // 3- Classes make it easier to organize, modify, and maintain
            // large applications.

            // 4- Classes are more suitable for complex objects and relationships
            // between different objects.

            #endregion
            #region Q2

            //public class Shipment
            // {
            //   public string TrackingCode { get; set; }
            // }

            // public class ExpressShipment : Shipment
            //  {
            //    public decimal ExtraFee { get; set; }
            //  }

            // a) Which class is the parent class?
            // Shipment is the Parent Class.

            // b) Which class is the child class?
            // ExpressShipment is the Child Class.

            // c) What members are inherited by ExpressShipment?
            // TrackingCode is inherited from the Shipment class.

            // d) Why is inheritance better than duplicating the same code in multiple classes?
            // 1- It improves code reusability.
            // 2- It saves time and effort by avoiding code duplication.
            // 3- It makes the code cleaner and easier to maintain.
            // 4- It makes modifying and updating the code easier.



            #endregion
            #region Practical OOP02

            #endregion

            #region Obj DeliveryCenter
            // Console.WriteLine("Enter Your CenterName");
            // string centerName =Console.ReadLine()!;//عشان يقرا من المستخدم ال centerName 
            // DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);//حطينا الاسم اللي اليوزر هيدحله وانشانا بيه DeliveryCenter //عشان عاملين جوا الDeliveryCenter( CTOR ==>string بياخد )
            // Console.WriteLine("Enter Your TrackingCode");
            // string trackingCode = Console.ReadLine()!;

            // Console.WriteLine("Enter Your Description");
            // string description = Console.ReadLine()!;
            // decimal weightValue;
            // Console.WriteLine("Enter Your Weight");
            // while (!decimal.TryParse(Console.ReadLine(), out weightValue))
            // {
            //     Console.WriteLine("Invalid number, try again");
            // }

            // decimal delFee;

            // Console.WriteLine("Enter Your DeliveryFee");

            //while (decimal.TryParse(Console.ReadLine()!, out delFee))
            // {
            //     Console.WriteLine("Invalid number, try again");
            // }

            // Console.WriteLine("Enter Your City");
            // string city=Console.ReadLine()!;

            // Console.WriteLine("Enter Your Street");
            // string street = Console.ReadLine()!;

            // int buildingNumber;
            // Console.WriteLine("Enter Your BuildingNumber");
            // while (!int.TryParse(Console.ReadLine(),out buildingNumber)){
            //     Console.WriteLine("Invalid number, try again");

            // }


            // DeliveryAddress address = new DeliveryAddress(city,street,buildingNumber);


            // Shipment shipment = new Shipment(trackingCode, description, weightValue, delFee, address);

            // Console.Clear();
            // Console.WriteLine(deliveryCenter);
            // Console.WriteLine(address);
            // Console.WriteLine(shipment);

            #endregion
            #region Create DeliveryCenter

            Console.WriteLine("Enter Center Name:");
            string centerName = Console.ReadLine()!;

            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);

            #endregion

            #region StandardShipment

            Console.WriteLine("\n--- Standard Shipment ---");

            Console.WriteLine("Enter Tracking Code:");
            string trackingCode1 = Console.ReadLine()!;

            Console.WriteLine("Enter Description:");
            string description1 = Console.ReadLine()!;

            Console.WriteLine("Enter Weight:");
            decimal weight1;
            while (!decimal.TryParse(Console.ReadLine(), out weight1))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter Delivery Fee:");
            decimal fee1;
            while (!decimal.TryParse(Console.ReadLine(), out fee1))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter City:");
            string city1 = Console.ReadLine()!;

            Console.WriteLine("Enter Street:");
            string street1 = Console.ReadLine()!;

            Console.WriteLine("Enter Building Number:");
            int building1;
            while (!int.TryParse(Console.ReadLine(), out building1))
                Console.WriteLine("Invalid number, try again");

            DeliveryAddress address1 =
                new DeliveryAddress(city1, street1, building1);

            StandardShipment standard =
                new StandardShipment(trackingCode1, description1,
                weight1, fee1, address1);

            #endregion

            #region ExpressShipment

            Console.WriteLine("\n--- Express Shipment ---");

            Console.WriteLine("Enter Tracking Code:");
            string trackingCode2 = Console.ReadLine()!;

            Console.WriteLine("Enter Description:");
            string description2 = Console.ReadLine()!;

            Console.WriteLine("Enter Weight:");
            decimal weight2;
            while (!decimal.TryParse(Console.ReadLine(), out weight2))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter Delivery Fee:");
            decimal fee2;
            while (!decimal.TryParse(Console.ReadLine(), out fee2))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter City:");
            string city2 = Console.ReadLine()!;

            Console.WriteLine("Enter Street:");
            string street2 = Console.ReadLine()!;

            Console.WriteLine("Enter Building Number:");
            int building2;
            while (!int.TryParse(Console.ReadLine(), out building2))
                Console.WriteLine("Invalid number, try again");

            DeliveryAddress address2 =
                new DeliveryAddress(city2, street2, building2);

            Console.WriteLine("Enter Express Extra Fee:");
            decimal extraFee;
            while (!decimal.TryParse(Console.ReadLine(), out extraFee))
                Console.WriteLine("Invalid number, try again");

            ExpressShipment express =
                new ExpressShipment(trackingCode2, description2,
                weight2, fee2, address2, extraFee);

            #endregion

            #region InternationalShipment

            Console.WriteLine("\n--- International Shipment ---");

            Console.WriteLine("Enter Tracking Code:");
            string trackingCode3 = Console.ReadLine()!;

            Console.WriteLine("Enter Description:");
            string description3 = Console.ReadLine()!;

            Console.WriteLine("Enter Weight:");
            decimal weight3;
            while (!decimal.TryParse(Console.ReadLine(), out weight3))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter Delivery Fee:");
            decimal fee3;
            while (!decimal.TryParse(Console.ReadLine(), out fee3))
                Console.WriteLine("Invalid number, try again");

            Console.WriteLine("Enter City:");
            string city3 = Console.ReadLine()!;

            Console.WriteLine("Enter Street:");
            string street3 = Console.ReadLine()!;

            Console.WriteLine("Enter Building Number:");
            int building3;
            while (!int.TryParse(Console.ReadLine(), out building3))
                Console.WriteLine("Invalid number, try again");

            DeliveryAddress address3 =
                new DeliveryAddress(city3, street3, building3);

            Console.WriteLine("Enter Destination Country:");
            string country = Console.ReadLine()!;

            Console.WriteLine("Enter Customs Fee:");
            decimal customsFee;
            while (!decimal.TryParse(Console.ReadLine(), out customsFee))
                Console.WriteLine("Invalid number, try again");

            InternationalShipment international =
                new InternationalShipment(trackingCode3, description3,
                weight3, fee3, address3, country, customsFee);

            #endregion
            #endregion

        }
    }
}
