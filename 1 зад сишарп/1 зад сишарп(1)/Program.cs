using System;
using System.IO;

namespace Testirovanie
{
    public class Program
    {
        static void Main(string[] args)
        {
            //FileStream file2 = new FileStream(@"D:\Test\users.txt", FileMode.Create);
            
        }
    }

    public class Authentication 
    {
        public static string path = @"D:\Test\users.txt";
        public static bool FileIsCreated(string path)
        {
            return File.Exists(path);
        }

        public static void ValidationData(string path, string login, string password)
        {
            if (!FileIsCreated(path))
            {
                throw new FileNotFoundException("Файл не был создан.");
            }
            if (string.IsNullOrEmpty(login))
                throw new EmptyLoginException("Указан пустой логин.");
            if (string.IsNullOrEmpty(password))
                throw new EmptyLoginException("Указан пустой пороль.");
        }

        public static bool Autorization(string login, string password)
        {
            ValidationData(path, login, password);
            using (StreamReader streamReader = new StreamReader(path))
            {
                string line;
                while ((line = streamReader.ReadLine()) != null)
                {
                    string[] sptiledLine = line.Split('/');
                    string readLogin = sptiledLine[0];
                    string readPassword = sptiledLine[1];
                    if (login.Equals(readLogin) && password.Equals(readPassword))
                        return true;
                    if (login.Equals(readLogin))
                    {
                        if (password.Equals(readPassword))
                            return true;
                        throw new InvalidPasswordException("Введен неверный пароль");
                    }
                }
            }
            throw new InvalidLoginException("Введен неверный логин");
        }

        public static bool Registration(string login, string password)
        {
            ValidationData(path, login, password);
            using (StreamWriter streamWriter = new StreamWriter(path))
            {
                streamWriter.WriteLine($"{login}/{password}");
            }
            return true;
        }

    }
    public class FileNotFoundException : Exception
    {
        public FileNotFoundException(string message) : base(message) { }
    }

    public class EmptyLoginException : Exception
    {
        public EmptyLoginException(string message) : base(message) { }
    }

    public class EmptyPasswordException : Exception
    {
        public EmptyPasswordException(string message) : base(message) { }
    }

    public class InvalidLoginException : Exception
    {
        public InvalidLoginException(string message) : base(message) { }
    }

    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException(string message) : base(message) { }
    }

    public class RepeatLoginException : Exception
    {
        public RepeatLoginException(string message) : base(message) { }
    }
}
