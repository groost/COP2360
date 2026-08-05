class Contractor
{
    public string name;
    public int number;
    public string startDate;

    public Contractor(string p_name, int p_number, string p_startDate)
    {
        name = p_name;
        number = p_number;
        startDate = p_startDate;
    }

    public void setName(string name)
    {
        this.name = name;
    }
    public void setNumber(int number)
    {
        this.number = number;
    }
    public void setStartDate(string startDate)
    {
        this.startDate = startDate;
    }

    public string getName()
    {
        return name;
    }

    public int getNumber()
    {
        return number;
    }

    public string getStartDate()
    {
        return startDate;
    }
}

class SubContractor : Contractor
{
    public int shift;
    public double hourly;

    public SubContractor(int p_shift, double p_hourly)
    {
        shift = p_shift;
        hourly = p_hourly;
    }

    public int getShift()
    {
        return shift;
    }

    public double getHourly()
    {
        return hourly;
    }

    public void setShift(int shift)
    {
        this.shift = shift;
    }

    public void setHourly(double hourly)
    {
        this.hourly = hourly;
    }

    public float getPay()
    {
        if(shift == 1)
        {
            return (float) hourly;
        }

        return 0.03 * (float) hourly;
    }
}

public class MainProgram
{
    static void Main(string[] args)
    {
        List<SubContractor> subcontractors = new List<SubContractor>();
        bool addMore = true;

        Console.WriteLine("=== Subcontractor Management System ===");

        while (addMore)
        {
            Console.WriteLine("\nEnter Subcontractor Details:");
            
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Contractor Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Start Date (MM/DD/YYYY): ");
            string startDate = Console.ReadLine();

            Console.Write("Shift (1 for Day, 2 for Night): ");
            int shift = int.Parse(Console.ReadLine());

            Console.Write("Hourly Pay Rate: $");
            double hourly = double.Parse(Console.ReadLine());

            // Instantiates the object with both base and derived properties
            SubContractor sub = new SubContractor(name, number, startDate, shift, hourly);
            subcontractors.Add(sub);

            Console.Write("\nDo you want to add another subcontractor? (yes/no): ");
            string response = Console.ReadLine().Trim().ToLower();
            if (response != "yes" && response != "y")
            {
                addMore = false;
            }
        }

        // Prints and demonstrates all created instances
        Console.WriteLine("\n=======================================");
        Console.WriteLine("Stored Subcontractor Records:");
        Console.WriteLine("=======================================");
        
        foreach (var sub in subcontractors)
        {
            string shiftText = (sub.getShift() == 1) ? "Day" : "Night";
            Console.WriteLine($"\nContractor #{sub.getNumber()}: {sub.getName()}");
            Console.WriteLine($"Start Date: {sub.getStartDate()}");
            Console.WriteLine($"Shift: {shiftText}");
            Console.WriteLine($"Base Hourly Rate: ${sub.getHourly():F2}");
            Console.WriteLine($"Computed Pay Rate: ${sub.getPay():F2}");
        }
    }

}