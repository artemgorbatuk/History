using Xunit;
using FluentAssertions;
using Repositories.Api;
using Datasources.Contexts;
using Datasources.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class UnitOfWorkTests : IDisposable
    {
        private readonly DbContextHistory _context;
        private readonly UnitOfWork _unitOfWork;

        public UnitOfWorkTests()
        {
            var options = new DbContextOptionsBuilder<DbContextHistory>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new DbContextHistory(options);
            _unitOfWork = new UnitOfWork(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        #region Инициализация

        [Fact]
        public void Constructor_WithValidContext_ShouldInitializeUnitOfWork()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DbContextHistory>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new DbContextHistory(options);

            // Act
            var unitOfWork = new UnitOfWork(context);

            // Assert
            unitOfWork.Should().NotBeNull();
            context.Dispose();
        }

        [Fact]
        public void Constructor_WithNullContext_ShouldThrowException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new UnitOfWork(null!));
        }

        #endregion

        #region Repositories

        [Fact]
        public void Persons_ShouldNotBeNull()
        {
            // Act
            var persons = _unitOfWork.Persons;

            // Assert
            persons.Should().NotBeNull();
        }

        [Fact]
        public void UnitOfWork_WithMultipleRepositories_ShouldWorkCorrectly()
        {
            // Act
            var persons = _unitOfWork.Persons;

            // Assert
            persons.Should().NotBeNull();
        }

        #endregion

        #region SaveChangesAsync

        [Fact]
        public async Task SaveChangesAsync_WithValidChanges_ShouldReturnPositiveCount()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);

            // Act
            var result = await _unitOfWork.SaveChangesAsync();

            // Assert
            result.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task SaveChangesAsync_WithNoChanges_ShouldReturnZero()
        {
            // Act
            var result = await _unitOfWork.SaveChangesAsync();

            // Assert
            result.Should().Be(0);
        }

        [Fact]
        public async Task SaveChangesAsync_WhenDatabaseError_ShouldThrowException()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _unitOfWork.SaveChangesAsync());
        }

        #endregion

        #region Transactions

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task BeginTransactionAsync_ShouldNotThrowException()
        {
            // Act & Assert
            await _unitOfWork.BeginTransactionAsync();
        }

        [Fact]
        public async Task BeginTransactionAsync_WithDatabaseError_ShouldThrowException()
        {
            // Arrange
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _unitOfWork.BeginTransactionAsync());
        }

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task CommitTransactionAsync_WithActiveTransaction_ShouldNotThrowException()
        {
            // Arrange
            await _unitOfWork.BeginTransactionAsync();

            // Act & Assert
            await _unitOfWork.CommitTransactionAsync();
        }

        [Fact]
        public async Task CommitTransactionAsync_WithNoTransaction_ShouldNotThrowException()
        {
            // Act & Assert
            await _unitOfWork.CommitTransactionAsync();
        }

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task CommitTransactionAsync_WithDatabaseError_ShouldThrowException()
        {
            // Arrange
            await _unitOfWork.BeginTransactionAsync();
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _unitOfWork.CommitTransactionAsync());
        }

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task RollbackTransactionAsync_WithActiveTransaction_ShouldNotThrowException()
        {
            // Arrange
            await _unitOfWork.BeginTransactionAsync();

            // Act & Assert
            await _unitOfWork.RollbackTransactionAsync();
        }

        [Fact]
        public async Task RollbackTransactionAsync_WithNoTransaction_ShouldNotThrowException()
        {
            // Act & Assert
            await _unitOfWork.RollbackTransactionAsync();
        }

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task RollbackTransactionAsync_WithDatabaseError_ShouldThrowException()
        {
            // Arrange
            await _unitOfWork.BeginTransactionAsync();
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _unitOfWork.RollbackTransactionAsync());
        }

        #endregion

        #region NestedTransactions

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task NestedTransactions_ShouldBeHandledCorrectly()
        {
            // Arrange & Act
            await _unitOfWork.BeginTransactionAsync();
            await _unitOfWork.BeginTransactionAsync();

            // Assert
            // Should not throw exception
        }

        #endregion

        #region FullTransactionWorkflow

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task FullTransactionWorkflow_BeginCommit_ShouldWorkCorrectly()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };

            // Act
            await _unitOfWork.BeginTransactionAsync();
            await _context.Persons.AddAsync(person);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            // Assert
            var savedPerson = await _context.Persons.FirstOrDefaultAsync();
            savedPerson.Should().NotBeNull();
            savedPerson.Name.Should().Be("John Doe");
        }

        [Fact(Skip = "InMemory database does not support transactions")]
        public async Task FullTransactionWorkflow_BeginRollback_ShouldWorkCorrectly()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };

            // Act
            await _unitOfWork.BeginTransactionAsync();
            await _context.Persons.AddAsync(person);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.RollbackTransactionAsync();

            // Assert
            var savedPerson = await _context.Persons.FirstOrDefaultAsync();
            savedPerson.Should().BeNull();
        }

        #endregion

        #region Dispose

        [Fact]
        public void Dispose_ShouldDisposeContext()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DbContextHistory>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new DbContextHistory(options);
            var unitOfWork = new UnitOfWork(context);

            // Act
            unitOfWork.Dispose();

            // Assert
            // Context should be disposed
            Assert.Throws<ObjectDisposedException>(() => context.Persons.Count());
        }

        [Fact]
        public void Dispose_ShouldNotThrowException()
        {
            // Act & Assert
            _unitOfWork.Dispose();
        }

        [Fact]
        public void UnitOfWork_WithDisposedContext_ShouldHandleGracefully()
        {
            // Arrange
            _context.Dispose();

            // Act & Assert
            var persons = _unitOfWork.Persons;
            persons.Should().NotBeNull();
        }

        #endregion

        #region AsyncMethods

        [Fact]
        public void AllMethods_ShouldBeAsync()
        {
            // Arrange
            var unitOfWorkType = typeof(UnitOfWork);

            // Act & Assert
            var saveChangesMethod = unitOfWorkType.GetMethod("SaveChangesAsync");
            saveChangesMethod.Should().NotBeNull();
            saveChangesMethod!.ReturnType.Should().Be(typeof(Task<int>));

            var beginTransactionMethod = unitOfWorkType.GetMethod("BeginTransactionAsync");
            beginTransactionMethod.Should().NotBeNull();
            beginTransactionMethod!.ReturnType.Should().Be(typeof(Task));

            var commitTransactionMethod = unitOfWorkType.GetMethod("CommitTransactionAsync");
            commitTransactionMethod.Should().NotBeNull();
            commitTransactionMethod!.ReturnType.Should().Be(typeof(Task));

            var rollbackTransactionMethod = unitOfWorkType.GetMethod("RollbackTransactionAsync");
            rollbackTransactionMethod.Should().NotBeNull();
            rollbackTransactionMethod!.ReturnType.Should().Be(typeof(Task));
        }

        #endregion
    }
}

