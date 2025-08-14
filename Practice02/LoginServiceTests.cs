using Moq;
using Repositories;

namespace Practice02
{
    [TestClass]
    public sealed class LoginServiceTests
    {
        [TestMethod]
        public void Login_WithValidCredentials_ReturnsTrue()
        {
            // Arrange
            var userRepoMock = new Mock<IUserRepository>();
            userRepoMock.Setup(r => r.ValidateUser("user@example.com", "password123")).Returns(true);
            var service = new LoginService(userRepoMock.Object);

            // Act
            var result = service.Login("user@example.com", "password123");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Login_WithInvalidPassword_ReturnsFalse()
        {
            // Arrange
            var userRepoMock = new Mock<IUserRepository>();
            userRepoMock.Setup(r => r.ValidateUser("user@example.com", "wrongpass")).Returns(false);
            var service = new LoginService(userRepoMock.Object);

            // Act
            var result = service.Login("user@example.com", "wrongpass");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Login_WithNonExistentEmail_ReturnsFalse()
        {
            // Arrange
            var userRepoMock = new Mock<IUserRepository>();
            userRepoMock.Setup(r => r.ValidateUser("noone@example.com", "password123")).Returns(false);
            var service = new LoginService(userRepoMock.Object);

            // Act
            var result = service.Login("noone@example.com", "password123");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Login_WithEmptyEmail_ThrowsArgumentException()
        {
            // Arrange
            var userRepoMock = new Mock<IUserRepository>();
            var service = new LoginService(userRepoMock.Object);

            // Act
            void act() => service.Login("", "password123");

            // Assert
            Assert.ThrowsException<ArgumentException>(act);
        }

        [TestMethod]
        public void Login_WithEmptyPassword_ThrowsArgumentException()
        {
            // Arrange
            var userRepoMock = new Mock<IUserRepository>();
            var service = new LoginService(userRepoMock.Object);

            // Act
            void act() => service.Login("user@example.com", "");

            // Assert
            Assert.ThrowsException<ArgumentException>(act);
        }
    }
}