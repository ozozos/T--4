
static void part1()
{
    string name;
    int age;
    int salary;
    Console.WriteLine("hello who are you???");
    name=Console.ReadLine();
    Console.WriteLine(" hello " + name + " how old are you?");
    age = Convert.ToInt32(Console.ReadLine());
 Console.WriteLine(" so your " + age + " thats cool how money you make?");
    salary = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine(" YOUR SOO BROKE LMAOOO ONLY " + salary.ToString("C"));

}
static void part2()
{
    string firsts;
    string last;
    string Grade;
    string ID;
    string login;
    string avg;
    Console.WriteLine("insert first name");
    firsts = Console.ReadLine();
    Console.WriteLine("insert last name");
    last = Console.ReadLine();
    Console.WriteLine("insert grade");
    Grade = Console.ReadLine();
    Console.WriteLine("isert ID");
    ID = Console.ReadLine();
    Console.WriteLine("insert login");
    login = Console.ReadLine();
    Console.WriteLine("insert grade avg");
    avg = Console.ReadLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("your information");
    Console.WriteLine("Login:\t\t" + login);
    Console.WriteLine("ID: \t\t" + ID);
    Console.WriteLine("Name: \t\t" + firsts + "," + last);
    Console.WriteLine("Average: \t" + avg);
    Console.WriteLine("grade: \t\t"+Grade);
}
static void part3()
{
    string name;
    int age;
    Console.WriteLine("hello. what's your name?");
    name = Console.ReadLine();
    Console.WriteLine("hey " + name + " how old are you?");
    age=Convert.ToInt32(Console.ReadLine());
int young = age - 5;
    int old = age + 5;
    Console.WriteLine("hey " + name + " did you know that in five years your gonna be " + old+" and five years ago you were " + young);

}
static void part4()
{
    double number1;
    double number2;
    double number3;
    double total;
    double divided;
    Console.WriteLine(" HELLO I am your personal calculator I can add any three numbers you give me and divide them by two!");
    Console.WriteLine("");
    Console.Write("tell me your first number?");
    number1 = Convert.ToDouble (Console.ReadLine());
    Console.WriteLine("thanks now tell me your second number!");
    number2 = Convert.ToDouble (Console.ReadLine());
    Console.WriteLine("thanks you! now the final number before i add them then divide them");
    number3 = Convert.ToDouble (Console.ReadLine());
    total = number1 + number2 + number3;
    Console.WriteLine("thanks a ton now combined they are " + total);
    divided = total / 2;
    Console.WriteLine("now divded by two its "+ divided);
}
static void part5()
{
    string item1;
    string item2;
    double price1;
    double price2;
    double total1;
    double discount;
    double subtotal;
    double tax;
    double TOTAL;
    Console.WriteLine("hello I will be your cashier for today let me know the name of the first item please");
    item1 = Console.ReadLine();
    Console.WriteLine("thanks now the price of the first item?");
    price1 = Convert.ToDouble(Console.ReadLine());
    Console.WriteLine("dope now the name of the second item please");
    item2 = (Console.ReadLine());
    Console.WriteLine("thanks for the last item now the price of it?");
    price2 = Convert.ToDouble(Console.ReadLine());
    total1 = price1 + price2;
    discount = total1 * 0.20;
    subtotal = total1 - discount;
    tax = subtotal * 0.13;
    TOTAL = subtotal + tax;
    Console.WriteLine("thanks for that now i like you so you get a 20% discount!! plus tax of course");
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Sales Receipt");
    Console.WriteLine();
    Console.WriteLine("Item one:\t " + item1);
    Console.WriteLine("price: \t" + price1.ToString("C"));
    Console.WriteLine("Item Two: \t" + item2);
    Console.WriteLine("Price: \t" + price2.ToString("C"));
    Console.WriteLine("==================");
    Console.WriteLine();
    Console.WriteLine("Total:\t" + total1.ToString("C"));
    Console.WriteLine("Discorunt (20%):\t" + discount.ToString("C"));
    Console.WriteLine("Subtotal:\t" + subtotal.ToString("C"));
    Console.WriteLine("Tax (13%);\t" + tax.ToString("C"));
    Console.WriteLine("===================");
    Console.WriteLine("Total Owed: " + TOTAL.ToString("C")); 


}
// CHANGE THE NUMBER AFTER PART_() TO WHAT EVER SECTION YOU WANT TO TEST
part1();