namespace Tack2
{
        internal class Program
        {
            static void Main(string[] args)
            {
                List<int> numbers = new List<int>();

                while (true)
                {
                    Console.WriteLine("P - Print numbers ");
                    Console.WriteLine("A - ADD number ");
                    Console.WriteLine("M - display mean the of number  ");
                    Console.WriteLine("S - display the smallest number  ");
                    Console.WriteLine("L - display the largest number  ");
                    Console.WriteLine("C - Clear the list   ");
                    Console.WriteLine("F - Find a number in the list  ");
                    Console.WriteLine("Q - Quit   ");
                    Console.WriteLine("Enter Your choice :  ");
                    char chooser = Convert.ToChar(Console.ReadLine());
                    switch (chooser)
                    {
                        // Print the numbers in the list
                        case 'p':
                        case 'P':
                            if (numbers.Count == 0)
                            {

                                Console.WriteLine("[] - the list is empty");
                            }
                            else
                            {
                                Console.Write("[ ");
                                for (int i = 0; i < numbers.Count; i++)
                                {
                                    Console.Write(numbers[i] + " ");
                                }

                                Console.WriteLine("]");
                            }

                            break;

                        // Add a number to the list
                        case 'a':
                        case 'A':

                            Console.WriteLine("Enter a number to add:");
                            int addnum = Convert.ToInt32(Console.ReadLine());
                            bool found2 = false;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == addnum)
                                {
                                    found2 = true;
                                    break;
                                }
                            }
                            if (found2)
                            {
                                Console.WriteLine("number already exeists in the list");

                            }
                            else
                            {
                                numbers.Add(addnum);
                                Console.WriteLine($"{addnum} added");
                            }
                            break;

                        // Calculate the mean of the numbers in the list
                        case 'm':
                        case 'M':

                            if (numbers.Count == 0)
                            {
                                Console.WriteLine("Unable to calculate the mean - no data");
                            }
                            else
                            {
                                int sum = 0;

                                for (int i = 0; i < numbers.Count; i++)
                                {
                                    sum += numbers[i];
                                }

                                double mean = (double)sum / numbers.Count;

                                Console.WriteLine("The mean is: " + mean);
                            }
                            break;


                        // Find the smallest number in the list
                        case 's':
                        case 'S':

                            if (numbers.Count == 0)
                            {
                                Console.WriteLine("list is empty");
                            }
                            else
                            {
                                int smallest = numbers[0];
                                for (int i = 1; i < numbers.Count; i++)
                                {
                                    if (numbers[i] < smallest)
                                    {
                                        smallest = numbers[i];
                                    }
                                }
                                Console.WriteLine("The smallest number is: " + smallest);
                            }
                            break;

                        // Find the largest number in the lis
                        case 'l':
                        case 'L':
                            if (numbers.Count == 0)
                            {
                                Console.WriteLine(" list is empty");
                            }
                            else
                            {
                                int largest = numbers[0];
                                for (int i = 1; i < numbers.Count; i++)
                                {
                                    if (numbers[i] > largest)
                                    {
                                        largest = numbers[i];
                                    }
                                }
                                Console.WriteLine("The largest number is: " + largest);
                            }
                            break;

                        // Clear the list
                        case 'c':
                        case 'C':
                            numbers.Clear();
                            Console.WriteLine("list cleared");
                            break;
                        // Find a number in the list
                        case 'f':
                        case 'F':
                            if (numbers.Count == 0)
                            {
                                Console.WriteLine("list is empty");
                            }
                            else
                            {
                                Console.WriteLine("Enter a number to find:");
                                int num = Convert.ToInt32(Console.ReadLine());
                                bool found = false;
                                for (int i = 0; i < numbers.Count; i++)
                                {
                                    if (numbers[i] == num)
                                    {
                                        found = true;

                                    }


                                }
                                if (found)
                                    Console.WriteLine($"Found is :{num} ");
                            }
                            break;

                        // Quit the program
                        case 'q':
                        case 'Q':
                            Console.WriteLine("Goodbye!");
                            return;

                    }

                }

            }
        }

}
