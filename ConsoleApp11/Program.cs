using System.Net;

namespace ConsoleApp11
{
    class Book
    {
        public int bookid;
        public string author;
        public string title;
        public bool isAvailable;
        public string printdetails()
        {
            Console.WriteLine($"the details are :{bookid},{author},{title},{isAvailable}");
            return $"the details are :{bookid},{author},{title},{isAvailable}";

        }
        public Book(int bookid,string title,string author,bool isAvailable) {
            this.bookid = bookid;
            this.author = author;
            this.title = title;
            this.isAvailable = isAvailable;
        }
        public void setbookid(int bookid)
        {
            this.bookid = bookid;
            
        }
        public void setauthor(string author)
        {
            this.author = author;
        }
        public void settitle(string title)
        {
            this.title = title;
        }
        public void setisAvailable(bool isAvailable)
        {
            this.isAvailable = isAvailable;
        }
        public int getbookid()
        {
           
            return bookid;
        }
        public string getauthor() {
           
            return author;
        }
        public string gettitle()
        {
           
            return title;
        }
        public bool getisAvailable()
        {
            
            return isAvailable;
        }

    }
    class Member
    {
       public int memberid;
       public string name;
        List<Book> BorrowedBooks = new List<Book>();
         public Member(int memberid,string name)
        {
            this.memberid = memberid;
            this.name = name;
        }
       public bool borrowbook(Book book)
        {
            BorrowedBooks.Add(book);
            return true;
        }
       public string printdetials()
        {
            Console.WriteLine($"the detials are:{memberid},{name}");
            return $"the detials are:{memberid},{name}";
        }
        public void setmemberid(int memberid)
        {
            this.memberid = memberid;
        }
        public void setname(string name)
        {
            this.name = name;
        }
        public int getmemberid()
        {
            
            return memberid;
        }
        public string getname()
        {
            
            return name;
        }

    }
    class Librarian
    {
        public int librarianid;
        string name1;
        string department;
         public Librarian(int librarianid,string name1,string department)
        {
            this.librarianid = librarianid;
            this.name1 = name1;
            this.department = department;
        }
        public string printdetails()
        {
            Console.WriteLine($"the detials are:{librarianid},{name1},{department}");
            return $"the detials are:{librarianid},{name1},{department}";
        }
        public void setlibrarianid(int librarianid)
        {
            this.librarianid = librarianid;
        }
        public void setname1(string name1)
        {
            this.name1 = name1;
        }
        public void setdepartment(string department)
        {
            this.department = department;
        }
        public int getlibrarianid()
        {
            
            return librarianid;
        }
        public string getname1()
        {
            
            return name1;
        }
        public string getdepartment()
        {
            
            return department;
        }
    }
    class librarymanager
    {
        List<Book> books = new List<Book>();
        List<Member> members = new List<Member>();
        List<Librarian> librarians = new List<Librarian>();
        public bool AddBook(Book book)
        {
            books.Add(book);
            Console.WriteLine("the book is added successfully:");
            return true;
        }
        public bool AddMember(Member member)
        {
            members.Add(member);
            Console.WriteLine("the member is added successfully");
            return true;
        }
        public bool Addlibrarian(Librarian librarian)
        {
            librarians.Add(librarian);
            Console.WriteLine("the librarian is added successfully");
            return true;
        }
        public Book findbook(int bookid)
        {
            foreach(Book book in books)
            {
                if (book.bookid == bookid) 
                {
                    return book;
                }
            }
            return null;
        }
        public Member findmember(int memberid)
        {
            foreach(Member member in members)
            {
                if (member.memberid == memberid)
                {
                    return member;
                }
            }
            return null;
        }
        public Librarian findlibrarian(int librarianid)
        {
            foreach(Librarian librarian in librarians)
            {
                if ( librarian.librarianid == librarianid)
                {
                    return librarian;
                }
            }
            return null;
        }
        public bool Borrowedbook(int memberid,int bookid)
        {
            Member member = findmember(memberid);
            Book book = findbook(bookid);
            if (book != null && member != null)
            {
                if (book.isAvailable)
                {
                    member.borrowbook(book);
                    book.isAvailable = false;
                    Console.WriteLine("the book is borrowed");
                    return true;
                }
            }
            Console.WriteLine("the book or member are not found");
            return false;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book(23545,"islamosama","MMA",true);
            book.setbookid(48683);
            book.setauthor("youssef");
            book.printdetails();
            Member member = new Member(35835, "amr");
            member.setmemberid(486393);
            member.setname("omar");
            member.printdetials();
            Librarian librarian = new Librarian(696926, "mohamed", "computer");
            librarian.setlibrarianid(489900);
            librarian.setname1("ahmed");
            librarian.printdetails();
            librarymanager librarymanager = new librarymanager();
            librarymanager.AddBook(book);
            librarymanager.AddMember(member);
            librarymanager.Addlibrarian(librarian);
            librarymanager.Borrowedbook(486393, 48683);
            librarymanager.findbook(4683);
            librarymanager.findlibrarian(489900);
            librarymanager.findmember(486393);
        }
    }
}
