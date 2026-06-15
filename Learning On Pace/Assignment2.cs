using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment2
{
    public class PhoneNumber
    {
        //public string Number { get; set; }
        string Phone;

        public PhoneNumber(string phone)
        {
            Phone = phone;
        }
        public void DisplayMaskedNumber()
        {
            string maskedNumber = (Phone.Substring(0, Phone.Length - 4) + "****");
            //string maskedNumber = new string('*', Phone.Length - 4) + lastFourDigits;

            Console.WriteLine("Masked Phone Number: " + maskedNumber);
        }
    }
}
