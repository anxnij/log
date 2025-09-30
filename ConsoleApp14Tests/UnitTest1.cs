
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConsoleApp14;
using System.Collections.Generic;

namespace ConsoleApp14Tests
{
    [TestClass]
    public class UnitTest1
    {
        private List<ClassUsers> users;

        [TestInitialize]
        public void Setup()
        {
            users = new List<ClassUsers>();
        }

        private bool Register(string login, string email, string password, string name)
        {
            foreach (var user in users)
            {
                if (user.Login == login)
                    return false; // логин уже существует
            }

            users.Add(new ClassUsers(login, email, password, name));
            return true;
        }

        [TestMethod]
        public void Register_NewUser_ShouldSucceed()
        {
            bool result = Register("newuser", "user@mail.com", "1234", "Name");
            Assert.IsTrue(result, "Регистрация нового пользователя должна быть успешной.");
        }

        [TestMethod]
        public void Register_DuplicateLogin_ShouldFail()
        {
            Register("duplicate", "first@mail.com", "pass1", "First");
            bool result = Register("duplicate", "second@mail.com", "pass2", "Second");
            Assert.IsFalse(result, "Регистрация с существующим логином должна быть отклонена.");
        }

        [TestMethod]
        public void RegisteredUser_Fields_ShouldBeCorrect()
        {
            Register("check", "email@mail.com", "pass", "Имя");
            var user = users.Find(u => u.Login == "check");
            Assert.IsNotNull(user);
            Assert.AreEqual("email@mail.com", user.Email);
            Assert.AreEqual("pass", user.Password);
            Assert.AreEqual("Имя", user.Name);
        }
    }
}
