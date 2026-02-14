
using System.Xml.Serialization;

Console.WriteLine("Account Management System");

string username = "devilgiant";
string password = "devilgiant321";

    Console.WriteLine("--LOGIN--");
    Console.Write("Enter Username: ");
    string Usernameinput = Console.ReadLine();

    Console.Write("Enter Password: ");
    string Passwordinput = Console.ReadLine();

if (Usernameinput == username && Passwordinput == password)
{
 Console.Write("Login Successful!");
}

else
{
    Console.Write("Login Failed!!");
}
   



