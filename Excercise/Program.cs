using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Excercise
{
    class Program
    {
        static List<Employee> listOfEmployees = new List<Employee>()
                {
                    new Employee() {Id = 208378456, FirstName = "Avrahaam", LastName = "Menachem", Age = 34, StartOfWorkingYear = 2012, CityAddress = "Haifa", StreetAddress = "Herztel", JobTitle = "Developer", PhoneNumber = "0587658763", GmailAddress = "Avrahaam3@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 209879653, FirstName = "Tzvi", LastName = "Vais", Age = 57, StartOfWorkingYear = 1996, CityAddress = "Haifa", StreetAddress = "Barzily", JobTitle = "Electronics Engineer", PhoneNumber = "0545673689", GmailAddress = "054567@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204678265, FirstName = "Shimon", LastName = "Cohen", Age = 45, StartOfWorkingYear = 2005, CityAddress = "Q.Moztkin", StreetAddress = "Bar Elan", JobTitle = "QA Tester", PhoneNumber = "0538769456", GmailAddress = "Shim05@gmail.com", Languages = new List<string>(){"Hebrew", "English", "French" } },
                    new Employee() {Id = 206989067, FirstName = "Moshe", LastName = "Dobolsky", Age = 24, StartOfWorkingYear = 2016, CityAddress = "Nesher", StreetAddress = "Shita", JobTitle = "QA Tester", PhoneNumber = "0589087345", GmailAddress = "Mosh90@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 207876845, FirstName = "David", LastName = "Tal", Age = 30, StartOfWorkingYear = 2009, CityAddress = "Haifa", StreetAddress = "Prachim", JobTitle = "Electronics Engineer", PhoneNumber = "0578906745", GmailAddress = "05789@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 203879564, FirstName = "Haim", LastName = "Buzaglo", Age = 42, StartOfWorkingYear = 1980, CityAddress = "Haifa", StreetAddress = "Michael", JobTitle = "Manager", PhoneNumber = "0548976832", GmailAddress = "Haim100@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204567898, FirstName = "Yaakov", LastName = "Genut", Age = 35, StartOfWorkingYear = 2003, CityAddress = "Aco", StreetAddress = "Begin", JobTitle = "Developer", PhoneNumber = "0589098793", GmailAddress = "38456@gmail.com", Languages = new List<string>(){"Hebrew", "English" , "French"} },
                    new Employee() {Id = 204578982, FirstName = "Shalom", LastName = "Levinsky", Age = 28, StartOfWorkingYear = 2014, CityAddress = "Haifa", StreetAddress = "Hertzel", JobTitle = "Developer", PhoneNumber = "0527854966", GmailAddress = "Shalom@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                    new Employee() {Id = 204567876, FirstName = "Meir", LastName = "Frid", Age = 37, StartOfWorkingYear = 2005, CityAddress = "Q.Motzkin", StreetAddress = "Bar eilan", JobTitle = "Secretary", PhoneNumber = "0548967835", GmailAddress = "054896@gmail.com", Languages = new List<string>(){"Hebrew", "English" } },
                };


        public double avgg()
        {
            return listOfEmployees.Average(e => e.Age);
        }
        public Employee maxage()
        {
            return listOfEmployees.Find(e=>e.Age==listOfEmployees.Max(t => t.Age));
        }

        public List<Employee> orderr()
        {
            return listOfEmployees.OrderBy(e=>e.Age).ToList();
        }

        public int sumStartOfWorkingYear()
        {
            return listOfEmployees.Sum( e=> 2026-e.StartOfWorkingYear);

        }

        public int sumWorkingYearbefor()
        {
            return listOfEmployees.Where(e => e.StartOfWorkingYear < 2000).Count();
        }

        public Employee meneger()
        {
            return listOfEmployees.FirstOrDefault(e=>e.JobTitle=="Manager");
        }

        public Employee Languagess()
        {
            return listOfEmployees.FirstOrDefault(e => e.Languages.Contains("French"));
        }

        public bool LastNameiscoen()
        {
            return listOfEmployees.Any(e=>e.LastName=="Cohen");
        }

        public bool allLanguagess(string l)
        {
            return listOfEmployees.All(e => e.Languages.Contains(l));
        }

        public  LinkedList<Employee> em()
        {
           
        }


        static void Main(string[] args)
        {

      
        }
    }
}
