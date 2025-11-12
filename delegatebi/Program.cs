using delegatebi;
using System.Diagnostics.Tracing;

internal class Program
{

    

    delegate void MathOperation(int x , int y);
    

    static void Sum(int x , int y)
    {
        Console.WriteLine(x + y);
    }
    static void Substract(int x , int y)
    {
        Console.WriteLine(x - y);
    }

    static void JustMethod(MathOperation third)
    {
        third(6, 5);
    }
     



    private static void Main(string[] args)
    {
        //შექმენი დელეგატი, რომელიც მიუთითებს ორ მეთოდზე: ერთს, რომელიც დაბეჭდავს ორ რიცხვის ჯამს, და მეორეს, რომელიც დაბეჭდავს მათ სხვაობას.



        MathOperation first = Sum;
        first += Substract;

        first(7, 2);

        var result = first.GetInvocationList();

        for (int i = 0; i < result.Count(); i++)
        {
            Console.WriteLine(result[i].Method.Name);
        }




        // დაწერე დელეგატი, რომელიც მიიღებს ორ რიცხვს და დააბრუნებს მათ ნამრავლს ლამბდა გამოთქმის(Expression) გამოყენებით.


        Func<int,int, int> second = (x,y) => x * y;
        Console.WriteLine(second(3,4));


        //შექმენი დელეგატი, რომელიც მიუთითებს ანონიმურ მეთოდზე, რომელიც დაბეჭდავს "Hello, World!"-ს.

        
        
        Action greet = () => Console.WriteLine("Hello world!");

        greet();


        //შექმენი მეთოდი, რომელიც დელეგატს მიიღებს პარამეტრად და დელეგატის მეშვეობით გამოიძახებს შესაბამის ფუნქციას. გამოიყენე ლამბდა ან ანონიმური მეთოდი.


        JustMethod(Sum);
        JustMethod(Substract);


        //დაწერე დელეგატი, რომელიც მიიღებს ორ რიცხვს და შეადარებს მათ ლამბდა გამოთქმის(Expression) გამოყენებით.


        Func<int, int,string> fourth = (x, y) =>
        {
            if (x > y)
            {
                return $"{x} ufro metia";
            }
            else if (x < y)
            {
                return $"{y} ufro metia";
            }
            return "tolebia";
        };


        Console.WriteLine(fourth(4,5));





        //შექმენი კლასი ორი სტატიკური მეთოდით (დამატება და გამოკლება). შემდეგ შექმენი დელეგატი და მიუთითე ამ მეთოდებზე, რომ ორივე მეთოდი გამოიძახოს.


        MathOperation fifth = MyMath.Sum;
        fifth += MyMath.Substract;


        fifth(2, 1);


        //შექმენი დელეგატი, რომელიც ერთდროულად მიუთითებს ორ მეთოდზე(დამატება და გამოკლება). შემდეგ, ამოიღე დამატების მეთოდი და დააკვირდი შედეგს.


        MathOperation sixth = Sum;
        sixth += Substract;

        sixth(7, 5);
        sixth -= Sum;
        sixth(7, 5);



        //დაწერე დელეგატი, რომელიც მიიღებს სტრიქონს და ანონიმური მეთოდის მეშვეობით მოაჭრის მას ბოლო სიმბოლოს.


        Func<string, string> seventh = (x) => 
        {
            string word = "";
            for (int i = 0; i < x.Length - 1; i++)
            {
                word += x[i];
            }

            return word;

        };


        string lastWord = seventh("jekoi");
        Console.WriteLine(lastWord);





        //შექმენი დელეგატი, რომელიც მიუთითებს როგორც სტატიკურ, ასევე არასტატიკურ მეთოდებზე და ორივე მეთოდს გამოიძახებს.

        MyMath myMethod = new MyMath();



        MathOperation eighth = MyMath.Sum;
        eighth += myMethod.Multiply;

        eighth(2, 3);


        //დაწერე დელეგატი, რომელიც მიიღებს სტრიქონს და დაბეჭდავს მას ლამბდა გამოთქმის(Expression) გამოყენებით



        Action<string> ninth = (x) => Console.WriteLine(x);


        ninth("mamamia");






    }
}