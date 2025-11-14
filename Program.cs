// See https://aka.ms/new-console-template for more information

using System.Diagnostics.Tracing;

int balance;
string level = " ";

Calculator(10,5);

int Calculator(int wins, int defeats)
{
     balance = wins - defeats;
    return balance;
}

if( balance <= 10 )
{
    level = "Iron";
}if( balance >= 11 && balance <=20 )
{
    level = "Bronze";
}if( balance >= 21 && balance <=50 )
{
    level = "Silver";
}if( balance >= 51 && balance <=80 )
{
    level = "Gold";
}if( balance >= 81 && balance <=90 )
{
    level = "Diamond";
}if( balance >= 91 && balance <=100 )
{
    level = "Legend";
}if (balance >= 101)
{
    level = "Immortal";
}

Console.WriteLine($"The Hero has a balance of **{balance}** and is at the level of **{level}**");