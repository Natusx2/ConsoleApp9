namespace ConsoleApp9
{
    internal class Program
    {
        class Worker
        {
            public Worker(string fn, int a, int s, DateTime hd)
            {
                FullName = fn;
                Age = a;
                Salary = s;
                HireDate = hd;
            }
            public string FullName { get; set; }
            private int age;
            public int Age
            {
                get { return age; }
                set
                {
                    if (value > 18 && value < 70)
                        age = value;
                    else
                        throw new Exception("Age cant be less than 18!");
                }
            }
            private int salary;
            public int Salary
            {
                get { return salary; }
                set
                {
                    if (value > 8000)
                        salary = value;
                    else
                        throw new Exception("Salary cant be less than 8000 grn!");
                }
            }
            private DateTime hireDate;
            public DateTime HireDate
            {
                get { return hireDate; }
                set
                {
                    if (value > DateTime.Now)
                        throw new Exception("Cant be in the future!");
                    else
                        hireDate = value;
                }
            }
             public int GetExperience()
            {
                int years = DateTime.Now.Year - HireDate.Year;
                if (DateTime.Now.DayOfYear < HireDate.DayOfYear)
                    years--;
                return years;
             }
            public override string ToString()
            {
                return $"Fullname: {FullName}; Age: {age}; Salary: {salary}; Hire date: {hireDate}";
            }
        }


        static void Main(string[] args)
        {
            Worker w = new Worker("Nibont T.R", 20, 32000, new DateTime(2023,03,12));
            Console.WriteLine(w);
            w.GetExperience();
        
        }
    }
}


