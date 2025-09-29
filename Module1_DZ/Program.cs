using System;
using System.Collections.Generic;
using System.Linq;
class Book
{
    public string Title { get; }
    public string Author { get; }
    public string ISBN { get; }
    public int Copies { get; private set; }

    public Book(string title, string author, string isbn, int copies)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        Copies = copies;
    }
    public bool BorrowCopy()
    {
        if (Copies > 0)
        {
            Copies--;
            return true;
        }
        return false;
    }

    public void ReturnCopy()
    {
        Copies++;
    }

    public void AddCopies(int count)
    {
        Copies += count;
    }
    public override string ToString()
    {
        return $"{Title} ({Author}), ISBN: {ISBN}, copies: {Copies}";
    }
}
class Reader
{
    public string Name { get; }
    public int Id { get; }
    public Reader(string name, int id)
    {
        Name = name;
        Id = id;
    }
    public override string ToString()
    {
        return $"Reader: {Name} (ID: {Id})";
    }
}

class Library
{
    private List<Book> books = new List<Book>();
    private List<Reader> readers = new List<Reader>();

    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine($"Добавлена книга: {book}");
    }

    public void RemoveBook(string isbn)
    {
        books.RemoveAll(b => b.ISBN == isbn);
        Console.WriteLine($"Книга с ISBN {isbn} удалена.");
    }

    public void RegisterReader(Reader reader)
    {
        readers.Add(reader);
        Console.WriteLine($"Зарегистрирован читатель: {reader}");
    }

    public void RemoveReader(int id)
    {
        readers.RemoveAll(r => r.Id == id);
        Console.WriteLine($"Читатель с ID {id} удален.");
    }

    public void BorrowBook(int readerId, string isbn)
    {
        var reader = readers.FirstOrDefault(r => r.Id == readerId);
        var book = books.FirstOrDefault(b => b.ISBN == isbn);

        if (reader == null)
        {
            Console.WriteLine("Читатель не найден!");
            return;
        }

        if (book == null)
        {
            Console.WriteLine("Книга не найдена!");
            return;
        }

        if (book.BorrowCopy())
        {
            Console.WriteLine($"{reader} взял книгу: {book.Title}");
        }
        else
        {
            Console.WriteLine($"Нет доступных экземпляров книги: {book.Title}");
        }
    }
    public void ReturnBook(int readerId, string isbn)
    {
        var reader = readers.FirstOrDefault(r => r.Id == readerId);
        var book = books.FirstOrDefault(b => b.ISBN == isbn);

        if (reader == null || book == null)
        {
            Console.WriteLine("Ошибка возврата: читатель или книга не найдены!");
            return;
        }

        book.ReturnCopy();
        Console.WriteLine($"{reader} вернул книгу: {book.Title}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();

        Book book1 = new Book("Война и мир", "Л. Толстой", "12345", 3);
        Book book2 = new Book("Преступление и наказание", "Ф. Достоевский", "67890", 2);

        library.AddBook(book1);
        library.AddBook(book2);

        Reader reader1 = new Reader("Аскар", 1);
        Reader reader2 = new Reader("Дильназ", 2);

        library.RegisterReader(reader1);
        library.RegisterReader(reader2);

        library.BorrowBook(1, "12345");
        library.BorrowBook(1, "12345");
        library.BorrowBook(1, "12345");
        library.BorrowBook(1, "12345");

        library.ReturnBook(1, "12345");
        library.BorrowBook(2, "12345");
    }
}