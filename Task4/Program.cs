class Program
{
    static void Main()
    {
        NepaliTeacher nt = new NepaliTeacher { Name = "Ram" };
        EnglishTeacher et = new EnglishTeacher { Name = "John" };

        nt.Teaching();
        nt.SalaryInfo();

        et.Teaching();
        et.SalaryInfo();
    }
}