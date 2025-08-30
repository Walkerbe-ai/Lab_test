using Microsoft.VisualStudio.TestTools.UnitTesting;
using Testirovanie;
using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Testirovanie.Tests
{
    [TestClass()]
    public class AuthenticationTests
    {
        [TestMethod()]
        public void FileIsCreate_ReturnTrue()
        {
            string path = @"D:\Test\users.txt";
            Assert.IsTrue(Authentication.FileIsCreated(path));
        }

        [TestMethod()]
        public void Auth_LogAdmin_Passwordasd_ShouldThrowInvalidPasswordException()
        {
            string path = @"D:\Test\users.txt";
            string login = "asd";
            string password = "admin";
            using (StreamWriter streamWriter = new StreamWriter(path))
            {
                streamWriter.WriteLine($"{login}/{password}");
            }
            Assert.ThrowsException<InvalidPasswordException>(() => Authentication.Autorization("asd","123")); 
        }

        [TestMethod()]
        public void Auth_LogAsd_PasswordAsda_ShouldThrowInvalidLoginException()
        {
            string path = @"D:\Test\users.txt";
            string login = "asd";
            string password = "admin";
            using (StreamWriter streamWriter = new StreamWriter(path))
            {
                streamWriter.WriteLine($"{login}/{password}");
            }
            Assert.ThrowsException<InvalidLoginException>(() => Authentication.Autorization("123", "admin"));
        }

        [TestMethod()]
        public void Auth_LogAdmin_PasswordAdmin_ReturnTrue()
        {
            string path = @"D:\Test\users.txt";
            string login = "admin";
            string password = "admin";
            using (StreamWriter streamWriter = new StreamWriter(path))
            {
                streamWriter.WriteLine($"{login}/{password}");
            }
            Assert.IsTrue(Authentication.Autorization("admin", "admin")); 
        }

        [TestMethod()]
        public void Reg_LogAdmin_PasswordAdmin_ShouldThrowRepeatLoginException()
        {
            
            string path = @"D:\Test\users.txt";
            string login = "neadmin";
            string password = "neadmin";
            Authentication.ValidationData(path,login,password);
            using (StreamWriter streamWriter = new StreamWriter(path))
            {
                streamWriter.WriteLine($"{login}/{password}");
            }
            Assert.ThrowsException<RepeatLoginException>(() => Authentication.Registration("neadmin", "neadmin")); 
        }

        [TestMethod()]
        public void Reg_LogNeAdmin_PasswordNeAdmin_ReturnTrue()
        {
            Assert.IsTrue(Authentication.Registration("neadmin", "neadmin"));
        }
    }
}