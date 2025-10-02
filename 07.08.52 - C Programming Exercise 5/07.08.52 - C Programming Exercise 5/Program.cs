//Andrew Stein
//This program allows the user to enter a number corasponding to a month/season and the program tells them a little quip
//11/13/2023


class monthoutput
{
    enum Months
    {
        January = 1,February, March, April, May, June, July, August, September, October, November, December

}
    static void Main()
    {
        Console.WriteLine("Please enter a month:");
        int month = Convert.ToInt32(Console.ReadLine());
        switch ((Months)month)
        {
            case Months.January:
            case Months.February:
            case Months.March:
                Console.WriteLine("Winter Season");
                break;
            case Months.April:
            case Months.May:
                Console.WriteLine("Spring Season");
                break;
            case Months.June:
            case Months.July:
            case Months.August:
                Console.WriteLine("SUMMER");
                break;
            case Months.September:
            case Months.October:
                Console.WriteLine("Fall season");
                break;
            case Months.November:
            case Months.December:
                Console.WriteLine("HOLIDAY");
                break;
            default:
                Console.WriteLine("Invalid Month");
                break;
        }
    }
}