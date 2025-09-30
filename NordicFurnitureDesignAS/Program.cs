namespace NordicFurnitureDesignAS
{
    internal class Program
    {
        static void Main()
        {   //
            string[] names = new string[10];
            string[] temp = {"Anna", "Bent", "Claus", "Dorte", "Erik"};
            string[] tempid = { "NF001", "NF002", "NF003", "NF004", "NF005" };
            temp.CopyTo(names, 0);

            foreach (string name in names)
            {
                Console.WriteLine(name);
            }




            List<string> ids = new List<string>();
            foreach (string id in tempid)
            {
                ids.Add(id); 
            }


            void AddID(string id){
                ids.Add(id);
            }

            void RemoveID(string id){
                ids.Remove(id);
            }
            
            bool findID(string id){
                return ids.Contains(id);
            }

            void ShowIDs(){
                foreach (string id in ids)
                {
                    Console.WriteLine(id);
                }
            }


            while (true)
            {
                try
                {
                    Console.WriteLine("Enter command (add, remove, find, show, exit):");
                    string input = Console.ReadLine();

                    switch (input)
                    {
                        case "add":
                            Console.WriteLine("Enter ID to add:");
                            string newId = Console.ReadLine();
                            AddID(newId);
                            break;
                        case "remove":
                            Console.WriteLine("Enter ID to remove:");
                            string removeId = Console.ReadLine();
                            RemoveID(removeId);
                            break;
                        case "find":
                            Console.WriteLine("Enter ID to find:");
                            string findId = Console.ReadLine();
                            bool found = findID(findId);
                            Console.WriteLine(found ? "ID found." : "ID not found.");
                            break;
                        case "show":
                            ShowIDs();
                            break;
                        case "exit":
                            return;
                        default:
                            Console.WriteLine("Unknown command. Available commands: add, remove, find, show, exit.");
                            break;
                    }
                }
                catch (Exception ex)
                {

                }
            }
        }
    }
}
