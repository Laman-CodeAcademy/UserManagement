using System;

namespace UserManagement
{
    public class Program
    {
        public static void Main(string[] args)
        {
            UserService userService = new UserService();
            Random rand = new Random();

            while (true)
            {
                Console.WriteLine("\n=== USER MANAGEMENT ===");
                Console.WriteLine("1. Show all users");
                Console.WriteLine("2. Create user");
                Console.WriteLine("3. Get user by ID");
                Console.WriteLine("4. Delete user by id");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("--- All Users ---");
                        User[] users = userService.GetAll();
                        for (int i = 0; i < users.Length; i++)
                        {
                            if (users[i] != null)
                                Console.WriteLine($"ID: {users[i].Id} | Name: {users[i].Name} | Email: {users[i].Email}");
                        }
                        break;

                    case "2":
                        Console.Write("Enter user name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter user email: ");
                        string email = Console.ReadLine();

                        User newUser = new User(name, email, rand);
                        userService.Create(newUser);
                        break;

                    case "3":
                        Console.Write("Enter user ID: ");
                        if (int.TryParse(Console.ReadLine(), out int findId))
                        {
                            User found = userService.GetById(findId);
                            if (found != null)
                                Console.WriteLine($"Found -> ID: {found.Id}, Name: {found.Name}, Email: {found.Email}");
                            else
                                Console.WriteLine("User not found.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID format.");
                        }
                        break;

                    case "4":
                        Console.Write("Enter ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                            userService.Delete(deleteId);
                        else
                            Console.WriteLine("Invalid ID format.");
                        break;

                    case "5":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }

    public class User
    {
        public int Id;
        public string Name;
        public string Email;

        public User(string name, string email, Random rand)
        {
            Id = rand.Next(1000, 9999);
            Name = name;
            Email = email;
        }
    }

    public class UserService
    {
        private User[] _users;

        public UserService()
        {
            _users = new User[10];
            Random rand = new Random();
            _users[0] = new User("Leman", "leman@example.com", rand);
            _users[1] = new User("Aysel", "aysel@example.com", rand);
            _users[2] = new User("AnaXanim", "anaxanim@example.com", rand);
            _users[3] = new User("Fatima", "fatima@example.com", rand);
            _users[4] = new User("Samaya", "samaya@example.com", rand);
        }

        public void Create(User user)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i] == null)
                {
                    _users[i] = user;
                    Console.WriteLine($"User '{user.Name}' added with ID {user.Id}");
                    return;
                }
            }
            Console.WriteLine("User list is full. Cannot add more users.");
        }

        public User GetById(int id)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i] != null && _users[i].Id == id)
                    return _users[i];
            }
            return null;
        }

        public User[] GetAll()
        {
            return _users;
        }

        public void Delete(int id)
        {
            for (int i = 0; i < _users.Length; i++)
            {
                if (_users[i] != null && _users[i].Id == id)
                {
                    Console.WriteLine($"User '{_users[i].Name}' (ID: {id}) deleted.");
                    _users[i] = null;
                    return;
                }
            }
            Console.WriteLine("User not found.");
        }
    }
}
