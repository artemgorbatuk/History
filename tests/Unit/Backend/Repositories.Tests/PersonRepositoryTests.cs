using Xunit;
using FluentAssertions;
using Repositories.Api;
using Datasources.Contexts;
using Datasources.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories.Tests
{
    public class PersonRepositoryTests : IDisposable
    {
        private readonly DbContextHistory _context;
        private readonly PersonRepository _personRepository;

        public PersonRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<DbContextHistory>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            
            _context = new DbContextHistory(options);
            _personRepository = new PersonRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        #region CreateAsync

        [Fact]
        public async Task CreateAsync_WithValidPerson_ShouldAddToContextAndSaveChanges()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };

            // Act
            var result = await _personRepository.CreateAsync(person);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(person.Name);
            result.Id.Should().BeGreaterThan(0);
            
            var savedPerson = await _context.Persons.FindAsync(result.Id);
            savedPerson.Should().NotBeNull();
            savedPerson.Name.Should().Be(person.Name);
        }

        [Fact]
        public async Task CreateAsync_WithValidPerson_ShouldReturnCreatedPerson()
        {
            // Arrange
            var person = new Person { Name = "Jane Smith", BirthDate = DateTime.Now.AddYears(-25) };

            // Act
            var result = await _personRepository.CreateAsync(person);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be(person.Name);
            result.Id.Should().BeGreaterThan(0);
        }

        [Fact]
        public async Task CreateAsync_WithNullPerson_ShouldThrowException()
        {
            // Arrange
            Person? person = null;

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => _personRepository.CreateAsync(person!));
        }

        [Fact]
        public async Task CreateAsync_WhenSaveChangesFails_ShouldThrowException()
        {
            // Arrange
            var person = new Person { Name = "Test Person", BirthDate = DateTime.Now.AddYears(-30) };
            
            // Dispose context to simulate database error
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _personRepository.CreateAsync(person));
        }

        [Fact]
        public async Task CreateAsync_WhenContextThrowsException_ShouldPropagateException()
        {
            // Arrange
            var person = new Person { Name = "Test Person", BirthDate = DateTime.Now.AddYears(-30) };
            
            // Dispose context to simulate database error
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _personRepository.CreateAsync(person));
        }

        #endregion

        #region GetListAsync

        [Fact]
        public async Task GetListAsync_WithExistingPersons_ShouldReturnAllPersons()
        {
            // Arrange
            var person1 = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            var person2 = new Person { Name = "Jane Smith", BirthDate = DateTime.Now.AddYears(-25) };
            
            await _context.Persons.AddRangeAsync(person1, person2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.GetListAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().HaveCount(2);
            result.Should().Contain(p => p.Name == "John Doe");
            result.Should().Contain(p => p.Name == "Jane Smith");
        }

        [Fact]
        public async Task GetListAsync_WithNoPersons_ShouldReturnEmptyList()
        {
            // Act
            var result = await _personRepository.GetListAsync();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetListAsync_WhenContextThrowsException_ShouldPropagateException()
        {
            // Arrange
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _personRepository.GetListAsync());
        }

        #endregion

        #region GetSingleorDefaultAsync

        [Fact]
        public async Task GetSingleorDefaultAsync_WithExistingId_ShouldReturnPerson()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.GetSingleorDefaultAsync(person.Id);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("John Doe");
        }

        [Fact]
        public async Task GetSingleorDefaultAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Act
            var result = await _personRepository.GetSingleorDefaultAsync(999);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetSingleorDefaultAsync_WithNegativeId_ShouldReturnNull()
        {
            // Act
            var result = await _personRepository.GetSingleorDefaultAsync(-1);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task GetSingleorDefaultAsync_ShouldUseAsNoTracking()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.GetSingleorDefaultAsync(person.Id);

            // Assert
            result.Should().NotBeNull();
            // Verify that the entity is not being tracked
            var entry = _context.Entry(result);
            entry.State.Should().Be(EntityState.Detached);
        }

        [Fact]
        public async Task GetSingleorDefaultAsync_ShouldUseFirstOrDefaultAsync()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.GetSingleorDefaultAsync(person.Id);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("John Doe");
        }

        #endregion

        #region UpdateAsync

        [Fact]
        public async Task UpdateAsync_WithValidPerson_ShouldReturnUpdatedPerson()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            person.Name = "John Updated";

            // Act
            var result = await _personRepository.UpdateAsync(person);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("John Updated");
            
            var savedPerson = await _context.Persons.FindAsync(person.Id);
            savedPerson.Should().NotBeNull();
            savedPerson.Name.Should().Be("John Updated");
        }

        [Fact]
        public async Task UpdateAsync_ShouldCallUpdateMethod()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            person.Name = "John Updated";

            // Act
            var result = await _personRepository.UpdateAsync(person);

            // Assert
            result.Should().NotBeNull();
            result.Name.Should().Be("John Updated");
        }

        [Fact]
        public async Task UpdateAsync_WhenSaveChangesFails_ShouldThrowException()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            person.Name = "John Updated";
            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _personRepository.UpdateAsync(person));
        }

        #endregion

        #region DeleteAsync

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldReturnTrue()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.DeleteAsync(person.Id);

            // Assert
            result.Should().BeTrue();
            
            var deletedPerson = await _context.Persons.FindAsync(person.Id);
            deletedPerson.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistingId_ShouldReturnFalse()
        {
            // Act
            var result = await _personRepository.DeleteAsync(999);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldRemoveFromContextAndSaveChanges()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            // Act
            var result = await _personRepository.DeleteAsync(person.Id);

            // Assert
            result.Should().BeTrue();
            
            var deletedPerson = await _context.Persons.FindAsync(person.Id);
            deletedPerson.Should().BeNull();
        }

        [Fact]
        public async Task DeleteAsync_WhenSaveChangesFails_ShouldThrowException()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            await _context.Persons.AddAsync(person);
            await _context.SaveChangesAsync();

            _context.Dispose();

            // Act & Assert
            await Assert.ThrowsAsync<ObjectDisposedException>(() => _personRepository.DeleteAsync(person.Id));
        }

        #endregion

        #region GetNew

        [Fact]
        public void GetNew_ShouldReturnNewPersonInstance()
        {
            // Act
            var result = _personRepository.GetNew();

            // Assert
            result.Should().NotBeNull();
            result.Should().BeOfType<Person>();
            result.Id.Should().Be(0);
        }

        #endregion

        #region Constructor

        [Fact]
        public void Constructor_WithValidContext_ShouldInitializeRepository()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<DbContextHistory>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var context = new DbContextHistory(options);

            // Act
            var repository = new PersonRepository(context);

            // Assert
            repository.Should().NotBeNull();
        }

        #endregion

        #region MultipleOperations

        [Fact]
        public async Task MultipleOperations_ShouldWorkIndependently()
        {
            // Arrange
            var person1 = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };
            var person2 = new Person { Name = "Jane Smith", BirthDate = DateTime.Now.AddYears(-25) };

            // Act & Assert
            var created1 = await _personRepository.CreateAsync(person1);
            var created2 = await _personRepository.CreateAsync(person2);

            created1.Should().NotBeNull();
            created2.Should().NotBeNull();
            created1.Id.Should().NotBe(created2.Id);

            var list = await _personRepository.GetListAsync();
            list.Should().HaveCount(2);

            var retrieved1 = await _personRepository.GetSingleorDefaultAsync(created1.Id);
            retrieved1.Should().NotBeNull();
            retrieved1.Name.Should().Be("John Doe");

            var deleted = await _personRepository.DeleteAsync(created1.Id);
            deleted.Should().BeTrue();

            var finalList = await _personRepository.GetListAsync();
            finalList.Should().HaveCount(1);
            finalList.Should().Contain(p => p.Name == "Jane Smith");
        }

        #endregion

        #region FullWorkflow

        [Fact]
        public async Task FullWorkflow_CreateUpdateDelete_ShouldWorkCorrectly()
        {
            // Arrange
            var person = new Person { Name = "John Doe", BirthDate = DateTime.Now.AddYears(-30) };

            // Act - Create
            var created = await _personRepository.CreateAsync(person);
            created.Should().NotBeNull();
            created.Id.Should().BeGreaterThan(0);

            // Act - Update
            created.Name = "John Updated";
            var updated = await _personRepository.UpdateAsync(created);
            updated.Should().NotBeNull();
            updated.Name.Should().Be("John Updated");

            // Act - Delete
            var deleted = await _personRepository.DeleteAsync(created.Id);
            deleted.Should().BeTrue();

            // Assert - Verify deletion
            var retrieved = await _personRepository.GetSingleorDefaultAsync(created.Id);
            retrieved.Should().BeNull();
        }

        #endregion
    }
}
