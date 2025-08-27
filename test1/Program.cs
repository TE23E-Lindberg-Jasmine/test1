int p1Hp = 100;
int p2Hp = 75;

string p1Name = "Micke";
string p2Name = "Martin";

Console.WriteLine($"{p1Name} vs {p2Name} - FIGHT!");


while (p1Hp <= 0 && p2Hp <= 0)

{

    Console.WriteLine($"{p1Name}: {p1Hp}");
    Console.WriteLine($"{p2Name}: {p2Hp}");

    p2Hp -= Random.Shared.Next(25);
    p1Hp -= Random.Shared.Next(15);

    

}



if (p1Hp <= 0 && p2Hp <= 0)
{

    Console.WriteLine($"{p1Name} och {p2Name} svimmade båda!");

}


else if (p2Hp <= 0)
{
    Console.WriteLine($"{p1Name} vann!");
}


else
{
    Console.WriteLine($"{p2Name} vann!");
}

Console.ReadLine();