string character = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

Random rand = new Random();
int passLength = 8;
string pass = "";

for (int n = 0; n < passLength; n++)
{
    int index = rand.Next(character.Length);
    pass += character[index];
}
Console.WriteLine($"Your password is : {pass}");