using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DSW03A1.BusinessLogic;

namespace DSW03A1.Presentation
{
    class PresentationLayer
    {
        static void Main(string[] args)
        {
            string option="0";
            void Menu()
            {
                
                Console.WriteLine("UJ Staff Generation System (UJ-SGS)");
                Console.WriteLine("=====================================");
                Console.WriteLine("1. Generate Staff Number");
                Console.WriteLine("2. View All Employee Records");
                Console.WriteLine("3. Exit");
                Console.WriteLine("=====================================");
                Console.Write("Select Option Above: ");
                option = Console.ReadLine();
            }
            Menu();
            while (option!="3")
            {
                switch (option)
                {
                    case "1":
                        {
                            Console.Write("Enter First Name: ");
                            string firstName = Console.ReadLine();
                            Console.Write("Enter Last Name: ");
                            string lastName = Console.ReadLine();
                            Console.Write("Enter Department Code: ");
                            string deptCode = Console.ReadLine();
                            Console.Write("Enter Employment Year: ");
                            string yearEmployeed=Console.ReadLine();
                            try
                            {
                                Convert.ToInt32(yearEmployeed);
                            }
                            catch (Exception e)
                            {
                                Console.WriteLine("EmployeeYear Must Be A Number! ");
                                Console.WriteLine();
                                break;
                            }
                            int employmentYear = Convert.ToInt32(yearEmployeed);

                            string staffNumber = BusinessLogicLayer.GenerateStaffNumber(firstName,lastName,deptCode,employmentYear);
                            if (staffNumber.Length>10)
                            {
                                Console.WriteLine(staffNumber);
                            }
                            else
                            {
                                Console.WriteLine($"Successfully Generated Staff Number <{staffNumber}>");
                            }
                            Menu();
                        }
                        break;
                    case "2":
                        {
                            List<string> employees = BusinessLogicLayer.GetAllEmployeeRecords();


                            Console.WriteLine("====================================");
                            Console.WriteLine($"All Employees: {employees.Count}");
                            Console.WriteLine("====================================");
                            foreach (string employee in employees)
                            {
                                Console.WriteLine(employee);
                            }
                            Menu();
                        }
                        break;
                        break;
                    default:
                        {
                            Console.Write("Please Select Valid input: ");
                            option = Console.ReadLine();
                        }
                        break;
                }
            }
            Console.WriteLine("Successfully Exited!");


            Console.ReadKey();
        }
    }
}
