using Assignment2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning_On_Pace
{
    public class NumberAssignment
    {
        public void NumberVerification() 
        {
            while (true)
            {
                Console.WriteLine("Enter your 11 digit number");
                string phoneNumber = Console.ReadLine();

                if(phoneNumber.Length < 11)
                {
                    Console.WriteLine("Incomplete number.");
                    continue;
                }
                else if(phoneNumber.Length > 11)
                {
                    Console.WriteLine("Number too much.");
                    continue;
                }

                NumberVerificationLogic(phoneNumber);
                break;
            }
        }

        public void NumberVerificationLogic(string phoneNumber)
        {
            for(int num = 0; num <= phoneNumber.Length; num++)
            {
                if(num > 7)
                {
                    Console.WriteLine("*");
                }
                else
                {
                    Console.WriteLine(phoneNumber[num]);
                }
            }
        }
    }
}
