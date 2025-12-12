// See https://aka.ms/new-console-template for more information
Console.WriteLine("------------------------------------------------");
Console.WriteLine("---------Compare Corresponding Elements---------");
Console.WriteLine("------------------------------------------------");
Console.WriteLine("Please enter the count of numbers for your lists");
var count = Convert.ToInt32(Console.ReadLine());
int[] firstArray = new int[count];
int[] secondArray = new int[count];

Console.WriteLine("Enter the numbers for the first array:");
for (int i = 0; i < count; i++)
{
  Console.Write($"Enter the element {i+1}: ");
  firstArray[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("Enter the numbers for the second array:");
for (int i = 0; i < count; i++)
{
  Console.Write($"Enter the element {i+1}: ");
  secondArray[i] = Convert.ToInt32(Console.ReadLine());
}

int[] result = new int[count];
for (int i = 0; i < count; i++)
{
  if(firstArray[i] == secondArray[i])
  result[i] = 0;
  else if(firstArray[i] > secondArray[i])
  result[i] = 1;
  else
    result[i] = -1;
}

Console.WriteLine("---------Compare Result---------");
for (int i = 0; i < count; i++)
{
  Console.Write($"{firstArray[i]}\t");
}
Console.WriteLine();

for (int i = 0; i < count; i++)
{
  Console.Write($"{secondArray[i]}\t");
}
Console.WriteLine();

for (int i = 0; i < count; i++)
{
  Console.Write($"{result[i]}\t");
}
Console.WriteLine();