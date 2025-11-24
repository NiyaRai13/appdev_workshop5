public class Teacher
{
    public string Name { get; set; }

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    public  void SalaryInfo()
    {
        Console.WriteLine("Salary information is confidential.");
    }
}

public class NepaliTeacher : Teacher
{
    public override void Teaching()
    {
        Console.WriteLine("Nepali teacher teaches in Nepali");
    }
}

public class EnglishTeacher : Teacher
{
    // No override - uses base class implementation
}