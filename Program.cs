using KitabxanaSistemi.Models;
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        //bize taskda verilen litab adlari ve onlarin yaaradlmasi
        Book b1 = new Book(1, "Martin Eden", "Jack London", 1909, 400);
        Book b2 = new Book(2, "1984", "George Orwell", 1949, 328);
        Book b3 = new Book(3, "Animal Farm", "George Orwell", 1945, 112);
        Book b4 = new Book(4, "Ağ Gəmi", "Cingiz Aytmatov", 1970, 200);
        Book b5 = new Book(5, "Qırıq Budaq", "Elçin", 1998, 350);

        b1.DisplayInfo();
        b2.DisplayInfo();
        b3.DisplayInfo();
        b4.DisplayInfo();
        b5.DisplayInfo();

        Console.WriteLine("--------------");

        // 2. Generic Library
        Library<Book> myLibrary = new Library<Book>("Milli Kitabxana");
        myLibrary.Add(b1);
        myLibrary.Add(b2);
        myLibrary.Add(b3);
        myLibrary.Add(b4);
        myLibrary.Add(b5);





        Console.WriteLine($"Kitab sayi: {myLibrary.Count()}");
        myLibrary.FindByIndex(0).DisplayInfo();
        myLibrary.FindByIndex(2).DisplayInfo();

        foreach (var book in myLibrary.GetAll())
        {
            book.DisplayInfo();
        }

        Console.WriteLine("----------");

        
        List<Member> members = new List<Member>();
        Member m1 = new Member(1, "Ali Memmedov", "ali@mail.com");
        Member m2 = new Member(2, "Leyla Hesenova", "leyla@mail.com");
        Member m3 = new Member(3, "Vüqar eliyev", "vuqar@mail.com");

        members.Add(m1);
        members.Add(m2);
        members.Add(m3);

        m1.BorrowBook(b1);
        m1.BorrowBook(b2);
        m1.DisplayBorrowedBooks();
        m1.ReturnBook(1);
        m1.DisplayBorrowedBooks();





        
        m1.BorrowBook(b3);
        m1.BorrowBook(b4);
        m1.BorrowBook(b5);
        m1.BorrowBook(b1); 

        Console.WriteLine("--------------------");

        // 4. Dictionary
        BookManager manager = new BookManager();
        manager.AddBook(b1);
        manager.AddBook(b2);
        manager.AddBook(b3);
        manager.AddBook(b4);
        manager.AddBook(b5);

        var orwellBooks = manager.GetBooksByAuthor("George Orwell");
        foreach (var book in orwellBooks) book.DisplayInfo();

        var aytmatovBooks = manager.GetBooksByAuthor("Cingiz Aytmatov");
        foreach (var book in aytmatovBooks) book.DisplayInfo();

        var londonBooks = manager.GetBooksByAuthor("Jack London");
        foreach (var book in londonBooks) book.DisplayInfo();

        var dostoBooks = manager.GetBooksByAuthor("Dostoyevski");
        Console.WriteLine(dostoBooks.Count == 0 ? "0 kitab tapildi" : "Kitab var");

        Console.WriteLine("-----------");



        
        manager.AddToWaitingQueue("Nigar");
        manager.AddToWaitingQueue("Reşad");
        manager.AddToWaitingQueue("Sebine");
        Console.WriteLine($"Növbədə: {manager.WaitingQueue.Count}");

        Console.WriteLine($"Xidmet eldirir {manager.ServeNextInQueue()}");
        Console.WriteLine($"Qaldi: {manager.WaitingQueue.Count}");

        Console.WriteLine($"Xidmet edilir: {manager.ServeNextInQueue()}");
        Console.WriteLine($"Qaldi: {manager.WaitingQueue.Count}");

        Console.WriteLine($"Xidmet edilir: {manager.ServeNextInQueue()}");
        Console.WriteLine($"Qaldi : {manager.WaitingQueue.Count}");

        Console.WriteLine("--------");




        // 6. Stack
        manager.ReturnBook(b1);
        manager.ReturnBook(b2);
        manager.ReturnBook(b3);
        Console.WriteLine($"Stackdeki kitablar: {manager.RecentlyReturned.Count}");

        Console.WriteLine($"Son qayidan: {manager.GetLastReturnedBook()?.Title}");
        manager.RecentlyReturned.Pop();
        Console.WriteLine($"Silinenden sora stack: {manager.RecentlyReturned.Count}");
        Console.WriteLine($"Indiki son kitab: {manager.GetLastReturnedBook()?.Title}");

        Console.WriteLine("----------");

        

        Book tapilan = manager.SearchByTitle("1984");
        tapilan?.DisplayInfo();

        Book tapilmayan = manager.SearchByTitle("Harry Potter");
        if (tapilmayan == null)
        {
            Console.WriteLine("Harry Potter tapilmadi, ");
        }

        Console.WriteLine("----------------");

        
        Console.WriteLine($"Umumi kitab: {manager.Books.Count}");
        Console.WriteLine($"Umumi uzv: {members.Count}");
        Console.WriteLine($"Novbede: {manager.WaitingQueue.Count}");
        Console.WriteLine($"Stackde: {manager.RecentlyReturned.Count}");

        int minYear = int.MaxValue;
        int maxYear = int.MinValue;

        foreach (var book in manager.Books)
        {
            if (book.Year < minYear) minYear = book.Year;
            if (book.Year > maxYear) maxYear = book.Year;
        }

        Console.WriteLine($"En kohne il: {minYear}");
        Console.WriteLine($"En yeni il: {maxYear}");

        Console.ReadLine();
    }
}