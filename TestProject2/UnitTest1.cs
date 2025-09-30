using NUnit.Framework;
using ConsoleApp14;
using System.Collections.Generic;

namespace TestProject2
{
    public class Tests
    {
        private List<ClassUsers> users;

        [SetUp]
        public void Setup()
        {
            users = new List<ClassUsers>();
        }

        private bool Register(string login, string email, string password, string name)
        {
            foreach (var user in users)
            {
                if (user.Login == login)
                    return false;
            }

            users.Add(new ClassUsers(login, email, password, name));
            return true;
        }

        [Test]
        public void Register_NewUser_ShouldSucceed()
        {
            bool result = Register("test1", "test@mail.com", "pass", "Èìÿ");
            Assert.IsTrue(result);
        }

        [Test]
        public void Register_DuplicateLogin_ShouldFail()
        {
            Register("user", "1@mail.com", "123", "One");
            bool result = Register("user", "2@mail.com", "456", "Two");
            Assert.IsFalse(result);
        }

        [Test]
        public void RegisteredUser_Fields_ShouldMatch()
        {
            Register("check", "mail@mail.com", "p123", "Test");
            var user = users.Find(u => u.Login == "check");
            Assert.IsNotNull(user);
            Assert.AreEqual("mail@mail.com", user.Email);
            Assert.AreEqual("p123", user.Password);
            Assert.AreEqual("Test", user.Name);
        }
    }
}
