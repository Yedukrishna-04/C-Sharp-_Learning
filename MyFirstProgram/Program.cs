using System.Reflection.Metadata.Ecma335;
using System.Threading.Tasks.Dataflow;

class Program
{
    private static void Main(string[] args)
    {
        int x; //intialization
        x = 22;//declaration

        int age;
        age = 21;

        double quantity = 182;
        String measurement = "cm";

        char c = '@';
        String str = "bro";
        String userName = c + str;
        Console.WriteLine(userName);

        String firstName = "Eivor";
        String lastName = "Ghost";
        String fullName = firstName + lastName;
        Console.WriteLine("My full name is:"+fullName);

        String height  = quantity + measurement;

        Console.WriteLine("My height is:"+height);

        //Console.WriteLine(age);
        Console.WriteLine("My age is:" + age);


        int y = 10;

        Boolean isAlive = true;
        Console.WriteLine("Is this person alive? Ans:"+isAlive);

        Console.ReadKey();
    }
}