using System.Runtime.InteropServices;

Console.WriteLine("Hello! What is your name?");
string name = Console.ReadLine();

Console.WriteLine("Thanks " + name +"!" + " How are you feeling today?\n");
Console.WriteLine("1- \t Great!");
Console.WriteLine("2- \t Okay..");
Console.WriteLine("3- \t Terrible!");

string input = Console.ReadLine();
Console.Write("\n");

if(input == "1")
{
    Console.WriteLine("Fantastic, continue to enjoy your day!");
}
else if(input == "2")
{
    Console.WriteLine("Meh? A walk may boost your mood.");
}
else if(input == "3")
{
    Console.WriteLine("Oh no, try jamming out to your favorite song!");
}
else
{
    Console.WriteLine("Please choose one of the options listed.");
}