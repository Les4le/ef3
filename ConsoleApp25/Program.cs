namespace ConsoleApp25
{
    internal class Program
    {
        static string connectionString =
                "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Movies;Integrated Security=True";

        static int currentUserId = -1;
        static string currentUsername = "";

        static void Main()
        {
            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MOVIES PLATFORM ===");
                Console.WriteLine("1. Реєстрація");
                Console.WriteLine("2. Авторизація");
                Console.WriteLine("0. Вихід");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register();
                        break;

                    case "2":
                        Login();
                        break;

                    case "0":
                        return;
                }
            }
        }

        static void Register()
        {
            Console.Clear();
            Console.WriteLine("=== Реєстрація ===");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "INSERT INTO Users (Username, Email, Password) VALUES (@u,@e,@p)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", password);

                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Користувач створений!");
            Console.ReadKey();
        }

        static void Login()
        {
            Console.Clear();
            Console.WriteLine("=== Авторизація ===");

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT Id, Username FROM Users WHERE Email=@e AND Password=@p";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", password);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    currentUserId = (int)reader["Id"];
                    currentUsername = reader["Username"].ToString();

                    UserMenu();
                }
                else
                {
                    Console.WriteLine("Невірні дані!");
                    Console.ReadKey();
                }
            }
        }

        static void UserMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== Вітаємо {currentUsername} ===");
                Console.WriteLine("1. Додати фільм");
                Console.WriteLine("2. Видалити мій фільм");
                Console.WriteLine("3. Редагувати профіль");
                Console.WriteLine("4. Мої фільми");
                Console.WriteLine("0. Вийти");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddMovie();
                        break;

                    case "2":
                        DeleteMovie();
                        break;

                    case "3":
                        EditProfile();
                        break;

                    case "4":
                        ShowMyMovies();
                        break;

                    case "0":
                        return;
                }
            }
        }

        static void AddMovie()
        {
            Console.Clear();

            Console.Write("Назва: ");
            string title = Console.ReadLine();

            Console.Write("Рік: ");
            int year = int.Parse(Console.ReadLine());

            Console.Write("Опис: ");
            string desc = Console.ReadLine();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "INSERT INTO Movies (Title,Year,Description,UserId) VALUES (@t,@y,@d,@u)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@t", title);
                cmd.Parameters.AddWithValue("@y", year);
                cmd.Parameters.AddWithValue("@d", desc);
                cmd.Parameters.AddWithValue("@u", currentUserId);

                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Фільм додано!");
            Console.ReadKey();
        }

        static void DeleteMovie()
        {
            ShowMyMovies();

            Console.Write("ID фільму для видалення: ");
            int id = int.Parse(Console.ReadLine());

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "DELETE FROM Movies WHERE Id=@id AND UserId=@u";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@u", currentUserId);

                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Фільм видалено!");
            Console.ReadKey();
        }

        static void ShowMyMovies()
        {
            Console.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "SELECT Id, Title, Year FROM Movies WHERE UserId=@u";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", currentUserId);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]} | {reader["Title"]} | {reader["Year"]}");
                }
            }
        }

        static void EditProfile()
        {
            Console.Clear();

            Console.Write("Новий username: ");
            string username = Console.ReadLine();

            Console.Write("Новий email: ");
            string email = Console.ReadLine();

            Console.Write("Новий пароль: ");
            string password = Console.ReadLine();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query =
                    "UPDATE Users SET Username=@u, Email=@e, Password=@p WHERE Id=@id";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@e", email);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@id", currentUserId);

                cmd.ExecuteNonQuery();
            }

            Console.WriteLine("Профіль оновлено!");
            Console.ReadKey();
        }
    }
}
