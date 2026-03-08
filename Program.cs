namespace Library
{
    public class Program
    {
        public enum EditType
        {
            ADD = 1, REMOVE, EXIT
        }

        public static byte ChoosingUserMode()
        {
            byte choosingUserMode = 0;

            Console.WriteLine("===========================================");
            Console.WriteLine("\tWelcom to Library System :)");
            Console.WriteLine("===========================================\n");
            Console.WriteLine("(#) Select User Mode : \n");
            Console.WriteLine("(*) Manager  => [1]");
            Console.WriteLine("(*) Reader   => [2]");

            do
            {
                Console.Write("\nEnter your choice [1 or 2] : ");
                byte.TryParse(Console.ReadLine(), out byte choos);
                choosingUserMode = choos;
            } while (choosingUserMode != 1 && choosingUserMode != 2);

            return choosingUserMode;
        }

        public static User? Login(User[] users, byte choosingUserMode)
        {
            bool loginCorrect = true;
            User? user = null;

            Console.WriteLine("===========================================");
            Console.WriteLine("\t\t  Login :)");
            Console.WriteLine("===========================================\n");

            do
            {
                if (!loginCorrect)
                    Console.WriteLine("\n(#) Sorry :(, you could try again.\n");

                Console.Write("(*) Enter Name     : ");
                string name = Console.ReadLine().Trim();

                Console.Write("(*) Enter Password : ");
                string password = Console.ReadLine().Trim();

                if ((UserMode)choosingUserMode == UserMode.MANAGER)
                    (loginCorrect, user) = User.SearchingForManager(users, name, password);
                else
                    (loginCorrect, user) = User.SearchingForReader(users, name, password);
            } while (!loginCorrect);
            return user;
        }

        public static byte ChoosingLibraryType()
        {
            byte choosingLibraryType = 0;

            Console.WriteLine("===========================================");
            Console.WriteLine("\t     Library System :)");
            Console.WriteLine("===========================================\n");
            Console.WriteLine("(#) Select Library Type : \n");
            Console.WriteLine("(*) Public Library     => [1]");
            Console.WriteLine("(*) University Library => [2]");

            do
            {
                Console.Write("\nEnter your choice [1 or 2] : ");
                byte.TryParse(Console.ReadLine(), out byte choos);
                choosingLibraryType = choos;
            } while (choosingLibraryType != 1 && choosingLibraryType != 2);

            return choosingLibraryType;
        }

        public static void ShowLibraryBooks(Library[] libraries, byte choosingLibraryType)
        {
            if ((LibraryType)choosingLibraryType == LibraryType.PUBLIC)
            {
                if (libraries[0].Mode == LibraryMode.OPEN)
                {
                    Console.Clear();
                    libraries[0].LibraryBookDisplay();
                }
                else
                    Console.WriteLine("\n\nSorry :(, the library is currently closed.");
            }
            else if ((LibraryType)choosingLibraryType == LibraryType.UNIVERSITY)
            {
                if (libraries[1].Mode == LibraryMode.OPEN)
                {
                    Console.Clear();
                    libraries[1].LibraryBookDisplay();
                }
                else
                    Console.WriteLine("\n\nSorry :(, the library is currently closed.");
            }
        }

        public static byte ChoosingEditType()
        {
            Console.Clear();
            byte choosingEditType = 0;
            Console.WriteLine("===========================================");
            Console.WriteLine("\t Managment Library System :)");
            Console.WriteLine("===========================================\n");
            Console.WriteLine("(#) Select Edit Type : \n");
            Console.WriteLine("(*) Add Book    => [1]");
            Console.WriteLine("(*) Remove Book => [2]");
            Console.WriteLine("(*) Exit        => [3]");
            do
            {
                Console.Write("\nEnter your choice [1 to 3] : ");
                byte.TryParse(Console.ReadLine(), out byte choos);
                choosingEditType = choos;
            } while (choosingEditType < 1 && choosingEditType > 3);
            return choosingEditType;
        }

        public static void AddBook(Library[] libraries, byte choosingLibraryType)
        {
            Console.WriteLine("\n\n-------------------------------------------");
            Console.WriteLine("\n(#) Add Book :");
            Console.Write("\n(*) Enter title : ");
            var title = Console.ReadLine().Trim();
            Console.Write("\n(*) Enter Author : ");
            var author = Console.ReadLine().Trim();
            Console.Write("\n(*) Enter ISBN : ");
            var _ISBN = Console.ReadLine().Trim();
            var numOfCopies = 0;
            do
            {
                Console.Write("\n(*) Enter Num Of Copies (Num > 0) : ");
                int.TryParse(Console.ReadLine(), out numOfCopies);
            } while (numOfCopies <= 0);
            Copy[] copies = new Copy[numOfCopies];
            for (var i = 0; i < numOfCopies; i++)
                copies[i] = new Copy();
            libraries[choosingLibraryType - 1].AddBook(
                new Book { Title = title, Author = author, ISBN = _ISBN, Copies = copies });
            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("\n(#) The book has been added.");
        }

        public static void RemoveBook(Library[] libraries, byte choosingLibraryType)
        {
            Console.WriteLine("\n\n-----------------------------");
            Console.WriteLine("\n(#) Remove Book :");
            Console.Write("\n(*) Enter Title : ");
            var title = Console.ReadLine().Trim();
            var removed = libraries[choosingLibraryType - 1].RemoveBook(title);
            Console.WriteLine("\n-----------------------------");
            if (removed)
                Console.WriteLine("\n\n(#) The book has been removed.");
            else
                Console.WriteLine("\n\n(#) The book has not been removed.");
        }

        public static void EditLibrary(Library[] libraries, byte choosingLibraryType)
        {
            var edit = "";
            do
            {
                Console.Write("\n\nDo you want to (add / remove) from the library? [Y | N] : ");
                edit = Console.ReadLine().Trim().ToLower();
            } while (edit != "y" && edit != "n");
            if (edit == "y")
            {
                var choosingEditType = ChoosingEditType();
                if ((EditType)choosingEditType == EditType.ADD)
                    AddBook(libraries, choosingLibraryType);
                else if ((EditType)choosingEditType == EditType.REMOVE)
                    RemoveBook(libraries, choosingLibraryType);
            }
        }

        public static void BorrowBook(Library[] libraries, byte choosingLibraryType)
        {
            var borrow = "";
            do
            {
                Console.Write("\n\nDo you want to borrow a book from the library? [Y | N] : ");
                borrow = Console.ReadLine().Trim().ToLower();
            } while (borrow != "y" && borrow != "n");
            if (borrow == "y")
            {
                Console.WriteLine("\n\n-----------------------------");
                Console.WriteLine("\n(#) Borrow Book :");
                Console.Write("\n(*) Enter Title : ");
                var title = Console.ReadLine().Trim();
                var indexBook = libraries[choosingLibraryType - 1].SerachingForBook(title);
                Console.WriteLine("\n-----------------------------");
                if (indexBook != -1)
                {
                    libraries[choosingLibraryType - 1].Books[indexBook].ConvertCopyToNotAvalible();
                    Console.WriteLine("\n\n(#) The book has been borrow.");
                    if (libraries[choosingLibraryType - 1].Books[indexBook].GetNumOfCopiesAvalible() <= 0)
                        libraries[choosingLibraryType - 1].RemoveBook(title);
                }
                else
                    Console.WriteLine("\n\n(#) The book has not been borrow.");
            }
        }

        public static void Main(string[] args)
        {
            User[] users =
            {
                new User{Name="Ahmad",Address="Tulkarem",PhoneNumber="0568251524",Password="A123",Mode=UserMode.MANAGER },
                new User{Name="Bilal",Address="Nablus",  PhoneNumber="0568251523",Password="B123" },
                new User{Name="Hilal",Address="Jenin",   PhoneNumber="0568251522",Password="H123" },
                new User{Name="Jouad",Address="Ramallah",PhoneNumber="0568251521",Password="J123" },
                new User{Name="Susan",Address="Hebron",  PhoneNumber="0568251520",Password="S123",Mode=UserMode.MANAGER },
            };

            var choosingUserMode = ChoosingUserMode();
            Console.Clear();
            var user = Login(users, choosingUserMode);
            Console.Clear();

            Copy[] copiesBook1 =
            {
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ }
            };
            Copy[] copiesBook2 =
            {
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{ },
                new Copy{ }
            };
            Copy[] copiesBook3 =
            {
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false }
            };
            Copy[] copiesBook4 =
            {
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{IsAvailable=false },
                new Copy{ },
                new Copy{ }
            };

            Book[] booksUniversity =
            {
                new Book{Title="C#",Author="Andres Hejlsberg",ISBN="978-0-13-601970-0",Copies=copiesBook1 },
                new Book{Title="Computer Networks",Author="Tim Berners-Lee",ISBN="978-0-13-601970-1",Copies=copiesBook2 },
                new Book{Title="OOP",Author="Alan Kay",ISBN="978-0-13-601970-2",Copies=copiesBook3 },
                new Book{Title="Data Structure",Author="Alan Kay",ISBN="978-0-13-601970-3",Copies=copiesBook4 }
            };
            Book[] booksPublic =
            {
                new Book{Title="Atomic Habits",Author="James Clear",ISBN="978-2-17-701986-0",Copies=copiesBook1 },
                new Book{Title="The Power Of Now",Author="Eckhart Tolle",ISBN="978-2-17-701986-1",Copies=copiesBook2 },
                new Book{Title="Think and Grow Rich",Author="Napoleon Hill",ISBN="978-2-17-701986-2",Copies=copiesBook3 },
                new Book{Title="The Great Gatsby",Author="F.Scott Fitzgerald",ISBN="978-2-17-701986-3",Copies=copiesBook4 }
            };

            Library[] libraries =
            {
                new PublicLibrary{Name="Plaetine Tech. Uni. Library",Address="Tulkarem",User=users[4],Books=booksPublic },
                new UniversityLibrary{Name="Central Public Library",Address="Ramallah",User=users[0],Books=booksUniversity }
            };

            do
            {
                var choosingLibraryType = ChoosingLibraryType();
                ShowLibraryBooks(libraries, choosingLibraryType);
                if (user?.Mode == UserMode.MANAGER && libraries[choosingLibraryType - 1].User == user)
                    EditLibrary(libraries, choosingLibraryType);
                else
                    BorrowBook(libraries, choosingLibraryType);
                Console.Write("\n\nPress any key .....");
                Console.ReadKey();
                Console.Clear();
            } while (true);
        }

    }

    #region USER

    public enum UserMode
    {
        MANAGER = 1, READER
    }

    public class User
    {
        public Guid ID { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = "NULL";

        public string Address { get; set; } = "NULL";

        public string PhoneNumber { get; set; } = "NULL";

        public string Password { get; set; } = "NULL";

        public UserMode Mode { get; set; } = UserMode.READER;

        public static int GetNumOfManager(User[] users)
        {
            var count = 0;
            foreach (User user in users)
                if (user.Mode is UserMode.MANAGER)
                    count++;
            return count;
        }

        public static int GetNumOfReader(User[] users)
        {
            var count = 0;
            foreach (User user in users)
                if (user.Mode is UserMode.READER)
                    count++;
            return count;
        }

        public static User[]? GetManagerMode(User[]? users)
        {
            if (users is null)
                return null;
            var count = 0;
            User[]? managers = new User[GetNumOfManager(users)];
            foreach (User user in users)
                if (user.Mode is UserMode.MANAGER)
                {
                    managers?[count] = user;
                    count++;
                }
            return managers;
        }

        public static User[]? GetReaderMode(User[]? users)
        {
            if (users is null)
                return null;
            var count = 0;
            User[]? Readers = new User[GetNumOfReader(users)];
            foreach (User user in users)
                if (user.Mode is UserMode.READER)
                {
                    Readers?[count] = user;
                    count++;
                }
            return Readers;
        }

        public static (bool, User?) SearchingForManager(User[]? users, string name, string password)
        {
            if (users is null || name is null || password is null)
                return (false, null);
            User[]? Managers = GetManagerMode(users);
            if (Managers is null)
                return (false, null);
            foreach (var manager in Managers)
                if ((name == manager.Name) && (password == manager.Password))
                    return (true, manager);
            return (false, null);
        }

        public static (bool, User?) SearchingForReader(User[]? users, string name, string password)
        {
            if (users is null || name is null || password is null)
                return (false, null);
            User[]? readers = GetReaderMode(users);
            if (readers is null)
                return (false, null);
            foreach (var reader in readers)
                if ((name == reader.Name) && (password == reader.Password))
                    return (true, reader);
            return (false, null);
        }

    }

    #endregion

    #region Book

    public class Copy
    {
        public Guid CopyID { get; set; } = Guid.NewGuid();

        public bool IsAvailable { get; set; } = true;
    }

    public class Book
    {
        private Copy[]? copies = null;

        public string Title { get; set; } = "NULL";

        public string Author { get; set; } = "NULL";

        public string ISBN { get; set; } = "NULL";

        public Copy[]? Copies
        {
            get => copies;
            set
            {
                if (value is not null && value.Length > 0)
                    copies = value;
            }
        }

        public int GetNumOfCopiesAvalible()
        {
            if (copies is null)
                return 0;
            var count = 0;
            foreach (var copy in Copies)
                if (copy.IsAvailable)
                    count++;
            return count;
        }

        public void ConvertCopyToNotAvalible()
        {
            if (GetNumOfCopiesAvalible() <= 0)
                return;
            foreach (var copy in Copies)
                if (copy.IsAvailable)
                {
                    copy.IsAvailable = false;
                    return;
                }
        }
    }

    #endregion

    #region Libraries

    public enum LibraryMode
    {
        OPEN, CLOSED, MAINTENANCE
    }

    public enum LibraryType
    {
        PUBLIC = 1, UNIVERSITY
    }

    public abstract class Library
    {
        public string Name { get; set; } = "NULL";

        public string Address { get; set; } = "NULL";

        public User? User { get; set; } = null;

        public Book[]? Books { get; set; } = null;

        public LibraryMode Mode { get; set; } = LibraryMode.OPEN;

        public void AddBook(Book newBook)
        {
            if (newBook is null)
                return;
            Book[] newBooks = new Book[Books.Length + 1];
            Array.Copy(Books, newBooks, Books.Length);
            newBooks[Books.Length] = newBook;
            Books = newBooks;
        }

        public bool RemoveBook(string Title)
        {
            if (Title is null)
                return false;
            int index = SerachingForBook(Title);
            if (index == -1)
                return false;
            Book[] books = new Book[Books.Length - 1];
            int j = 0;
            for (int i = 0; i < Books.Length; i++)
                if (i != index)
                {
                    books[j] = Books[i];
                    j++;
                }
            Books = books;
            return true;
        }

        public int SerachingForBook(string Title)
        {
            if (Title is null || Books is null)
                return (-1);
            for (var i = 0; i < Books.Length; i++)
                if (Books[i].Title == Title)
                    return (i);
            return (-1);
        }

        public bool LibraryBookDisplay()
        {
            if (this.Books is null)
                return false;
            Console.WriteLine("\t\t\t    ===========================================");
            Console.WriteLine("\t\t\t\t           Display Book :)");
            Console.WriteLine("\t\t\t    ===========================================\n");
            Console.WriteLine($"│ title".PadRight(27) + '│' + " Author".PadRight(24) + '│' + " ISBN".PadRight(24) + '│' + " Copies Av.".PadRight(12) + '│');
            Console.WriteLine($"┌─────────────────────────────────────────────────────────────────────────────────────────┐");
            foreach (var book in this.Books)
            {
                if (book is not null)
                {
                    Console.WriteLine($"│ {book.Title.PadRight(24)} │ {book.Author.PadRight(22)} │ {book.ISBN.PadRight(22)} │ {book.GetNumOfCopiesAvalible().ToString().PadRight(10)} │");
                    Console.WriteLine($"├─────────────────────────────────────────────────────────────────────────────────────────┤");
                }
            }
            return true;
        }

    }

    public class PublicLibrary : Library
    {

    }

    public class UniversityLibrary : Library
    {

    }

    #endregion

}


// Copy ==> class ==> (int)CopyID , (bool)IsAvailable  
// Book ==> class ==> (string)Title , (string)Author , (string)ISBN , (CopyBook[])Copies

// UserMode ==> Enum ==> MANAGER , READER
// User ==> class ==> (int)ID , (string)Name

// LibraryMode ==> Enum ==> OPEN , CLOSED , MAINTENANCE
// Library ==> Abstract ==> (string)Name , (string)Address , (Manager)manager , (Book[])books , (LibraryMode)mode
// PublicLibrary ==> class ==> .........
// UniversityLibrary ==> class ==>.......
