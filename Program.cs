int volumeBox = 10000;
List <Subject> box = new List<Subject>();
do
{   
    Console.WriteLine($"Capacity: {volumeBox}"); 
    Console.WriteLine("Choose one of the options:\nAdd new oblect: 1\nDelete object: 2\nView all object: 3\nExit: 0\n");    
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            
            Console.WriteLine("Enter name object");
            string name = Console.ReadLine();

            Console.WriteLine("Enter width object");
            int width = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter height object");
            int height = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter length object");
            int length = int.Parse(Console.ReadLine());

            if (width <= 0 || height <= 0 || length <= 0)
            {
                Console.WriteLine("Dimensions must be positive!\n");
                break;
            }
            
            Subject person = new Subject(name, width, height, length);

            int volume = width * height * length;
            if (volume <= volumeBox)
            {
                box.Add(person);
                Console.WriteLine($"Greate! The {name} has been added\n");
                volumeBox -= volume;            
            }else { Console.WriteLine("The limit has expired, try again\n"); }
            break;

        case 2:
            bool found = false;
            Console.WriteLine("Enter name object for deleded\n");
            string select = Console.ReadLine();

            for (int i = box.Count - 1; i >= 0; i--)
            {
                if (box[i].Name == select)
                {                    
                    Console.WriteLine($"{box[i].Name} deleded of box\n");
                    volumeBox += box[i].Width * box[i].Height * box[i].Length;
                    box.RemoveAt(i);
                    found = true;
                }
            }
            if (found == false) Console.WriteLine("There is no such object");
            break;

        case 3:
            Console.WriteLine("List of object:\n");
            for (int i = 0; i < box.Count; i++)
            {
                Console.WriteLine($"{box[i].Name}\n");
            }
            break;

        default:
            Console.WriteLine("There in so such option\n");
            break;

        case 0:
            return;
            
    }

} while (true);
class Subject
{
    public string Name { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public int Length { get; set; }

    public Subject(string name, int width, int height, int length)
    {
        Name = name;
        Width = width;
        Height = height;
        Length = length;
    }    
}

