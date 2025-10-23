using Xunit;
using Moq;
using FluentAssertions;
using Services.Api;
using Services.Models;
using Repositories.Api;
using Datasources.Models;

namespace Services.Tests
{
    public class PersonServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly Mock<IPersonRepository> _mockPersonRepository;
        private readonly PersonService _personService;

        public PersonServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _mockPersonRepository = new Mock<IPersonRepository>();
            _mockUnitOfWork.Setup(x => x.Persons).Returns(_mockPersonRepository.Object);
            _personService = new PersonService(_mockUnitOfWork.Object);
        }

        #region DisplayCreatePageAsync

        [Fact]
        public async Task DisplayCreatePageAsync_ShouldReturnDisplayCreateResponse()
        {
            var result = await _personService.DisplayCreatePageAsync();

            result.Should().NotBeNull();
            result.Should().BeOfType<PersonDisplayCreateResponse>();
        }

        [Fact]
        public async Task DisplayCreatePageAsync_ShouldSetGeneratedAt()
        {
            var result = await _personService.DisplayCreatePageAsync();

            result.GeneratedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        }

        [Fact]
        public async Task DisplayCreatePageAsync_ShouldNotCallRepository()
        {
            var _ = await _personService.DisplayCreatePageAsync();

            _mockUnitOfWork.VerifyGet(u => u.Persons, Times.Never);
            _mockPersonRepository.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task DisplayCreatePageAsync_ShouldBeAsync()
        {
            var startTime = DateTime.UtcNow;
            var result = await _personService.DisplayCreatePageAsync();
            var endTime = DateTime.UtcNow;

            result.Should().NotBeNull();
            (endTime - startTime).TotalMilliseconds.Should().BeLessThan(1000); // Проверяем, что выполнилось быстро (синхронно)
        }

        #endregion

        #region CreateAsync

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldCreatePerson()
        {
            var request = new PersonCreateRequest
            {
                Name = "Test",
                BirthDate = new DateTime(1990, 1, 1),
                DeathDate = null,
                BirthPlace = "Place",
                Biography = "Bio",
                PhotoUrl = "http://photo"
            };

            var newModel = new Person();
            var createdModel = new Person { Id = 42, Name = request.Name };

            _mockPersonRepository.Setup(r => r.GetNew()).Returns(newModel);
            _mockPersonRepository.Setup(r => r.CreateAsync(newModel)).ReturnsAsync(createdModel);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var response = await _personService.CreateAsync(request);

            response.Should().NotBeNull();
            response.Id.Should().Be(42);
            response.Name.Should().Be("Test");
        }

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldMapProperties()
        {
            var capturedModel = default(Person);
            var request = new PersonCreateRequest
            {
                Name = "Name X",
                BirthDate = new DateTime(2000, 2, 2),
                DeathDate = new DateTime(2020, 2, 2),
                BirthPlace = "BP",
                Biography = "BIO",
                PhotoUrl = "URL"
            };

            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository
                .Setup(r => r.CreateAsync(It.IsAny<Person>()))
                .Callback<Person>(m => capturedModel = m)
                .ReturnsAsync(() => capturedModel ?? new Person());
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.CreateAsync(request);

            capturedModel.Should().NotBeNull();
            capturedModel!.Name.Should().Be(request.Name);
            capturedModel.BirthDate.Should().Be(request.BirthDate);
            capturedModel.DeathDate.Should().Be(request.DeathDate);
            capturedModel.BirthPlace.Should().Be(request.BirthPlace);
            capturedModel.Biography.Should().Be(request.Biography);
            capturedModel.PhotoUrl.Should().Be(request.PhotoUrl);
        }

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldCallRepositoryCreate()
        {
            var request = new PersonCreateRequest { Name = "T" };
            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository.Setup(r => r.CreateAsync(fresh)).ReturnsAsync(new Person { Id = 1, Name = "T" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.CreateAsync(request);

            _mockPersonRepository.Verify(r => r.CreateAsync(fresh), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldCallSaveChanges()
        {
            var request = new PersonCreateRequest { Name = "T" };
            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository.Setup(r => r.CreateAsync(fresh)).ReturnsAsync(new Person { Id = 1, Name = "T" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.CreateAsync(request);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldReturnCreateResponse()
        {
            var request = new PersonCreateRequest { Name = "Alpha" };
            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository.Setup(r => r.CreateAsync(fresh)).ReturnsAsync(new Person { Id = 7, Name = "Alpha" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _personService.CreateAsync(request);

            result.Should().BeOfType<PersonCreateResponse>();
            result.Id.Should().Be(7);
            result.Name.Should().Be("Alpha");
        }

        [Fact]
        public async Task CreateAsync_WithValidRequest_ShouldMapResponseProperties()
        {
            // TODO: Проверить маппинг свойств в ответ
        }

        [Fact]
        public async Task CreateAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.CreateAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        [Fact]
        public async Task CreateAsync_WithInvalidRequest_ShouldThrowException()
        {
            var invalidRequest = new PersonCreateRequest { Name = "" }; // Пустое имя

            Func<Task> act = () => _personService.CreateAsync(invalidRequest);

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Name*");
        }

        [Fact]
        public async Task CreateAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            var request = new PersonCreateRequest { Name = "Test" };
            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository.Setup(r => r.CreateAsync(fresh))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            Func<Task> act = () => _personService.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Database error");
        }

        [Fact]
        public async Task CreateAsync_WhenSaveChangesFails_ShouldPropagateException()
        {
            var request = new PersonCreateRequest { Name = "Test" };
            var fresh = new Person();
            _mockPersonRepository.Setup(r => r.GetNew()).Returns(fresh);
            _mockPersonRepository.Setup(r => r.CreateAsync(fresh)).ReturnsAsync(new Person { Id = 1, Name = "Test" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync())
                .ThrowsAsync(new InvalidOperationException("Save failed"));

            Func<Task> act = () => _personService.CreateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Save failed");
        }

        #endregion

        #region DisplayUpdatePageAsync

        [Fact]
        public async Task DisplayUpdatePageAsync_WithExistingId_ShouldReturnDisplayUpdateResponse()
        {
            var request = new PersonDisplayUpdateRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test", BirthDate = DateTime.Now.AddYears(-30) };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayUpdatePageAsync(request);

            result.Should().NotBeNull();
            result.Should().BeOfType<PersonDisplayUpdateResponse>();
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_WithExistingId_ShouldMapProperties()
        {
            var request = new PersonDisplayUpdateRequest { Id = 1 };
            var existingPerson = new Person 
            { 
                Id = 1, 
                Name = "John Doe", 
                BirthDate = new DateTime(1990, 1, 1),
                DeathDate = new DateTime(2020, 1, 1),
                BirthPlace = "New York",
                Biography = "Test biography",
                PhotoUrl = "http://example.com/photo.jpg"
            };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayUpdatePageAsync(request);

            result.Id.Should().Be(1);
            result.Name.Should().Be("John Doe");
            result.BirthDate.Should().Be(new DateTime(1990, 1, 1));
            result.DeathDate.Should().Be(new DateTime(2020, 1, 1));
            result.BirthPlace.Should().Be("New York");
            result.Biography.Should().Be("Test biography");
            result.PhotoUrl.Should().Be("http://example.com/photo.jpg");
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_WithExistingId_ShouldCallRepositoryGetSingle()
        {
            var request = new PersonDisplayUpdateRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var _ = await _personService.DisplayUpdatePageAsync(request);

            _mockPersonRepository.Verify(r => r.GetSingleorDefaultAsync(1), Times.Once);
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_WithNonExistingId_ShouldThrowException()
        {
            var request = new PersonDisplayUpdateRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            Func<Task> act = () => _personService.DisplayUpdatePageAsync(request);

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*not found*");
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.DisplayUpdatePageAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            var request = new PersonDisplayUpdateRequest { Id = 1 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            Func<Task> act = () => _personService.DisplayUpdatePageAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Database error");
        }

        #endregion

        #region UpdateAsync

        [Fact]
        public async Task UpdateAsync_WithValidRequest_ShouldUpdatePerson()
        {
            var request = new PersonUpdateRequest 
            { 
                Id = 1, 
                Name = "Updated Name", 
                BirthDate = new DateTime(1985, 5, 15),
                DeathDate = null,
                BirthPlace = "Updated Place",
                Biography = "Updated biography",
                PhotoUrl = "http://updated.com/photo.jpg"
            };
            var existingPerson = new Person { Id = 1, Name = "Old Name" };
            var updatedPerson = new Person { Id = 1, Name = "Updated Name" };
            
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.UpdateAsync(It.IsAny<Person>())).ReturnsAsync(updatedPerson);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _personService.UpdateAsync(request);

            result.Should().NotBeNull();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Updated Name");
        }

        [Fact]
        public async Task UpdateAsync_WithValidRequest_ShouldMapProperties()
        {
            var request = new PersonUpdateRequest 
            { 
                Id = 1, 
                Name = "New Name", 
                BirthDate = new DateTime(1990, 1, 1),
                DeathDate = new DateTime(2020, 1, 1),
                BirthPlace = "New Place",
                Biography = "New biography",
                PhotoUrl = "http://new.com/photo.jpg"
            };
            var existingPerson = new Person { Id = 1, Name = "Old Name" };
            Person? capturedPerson = null;
            
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.UpdateAsync(It.IsAny<Person>()))
                .Callback<Person>(p => capturedPerson = p)
                .ReturnsAsync(new Person { Id = 1, Name = "New Name" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.UpdateAsync(request);

            capturedPerson.Should().NotBeNull();
            capturedPerson!.Name.Should().Be("New Name");
            capturedPerson.BirthDate.Should().Be(new DateTime(1990, 1, 1));
            capturedPerson.DeathDate.Should().Be(new DateTime(2020, 1, 1));
            capturedPerson.BirthPlace.Should().Be("New Place");
            capturedPerson.Biography.Should().Be("New biography");
            capturedPerson.PhotoUrl.Should().Be("http://new.com/photo.jpg");
        }

        [Fact]
        public async Task UpdateAsync_WithValidRequest_ShouldCallRepositoryUpdate()
        {
            var request = new PersonUpdateRequest { Id = 1, Name = "Test" };
            var existingPerson = new Person { Id = 1, Name = "Old" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.UpdateAsync(It.IsAny<Person>())).ReturnsAsync(new Person { Id = 1, Name = "Test" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.UpdateAsync(request);

            _mockPersonRepository.Verify(r => r.UpdateAsync(It.IsAny<Person>()), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithValidRequest_ShouldCallSaveChanges()
        {
            var request = new PersonUpdateRequest { Id = 1, Name = "Test" };
            var existingPerson = new Person { Id = 1, Name = "Old" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.UpdateAsync(It.IsAny<Person>())).ReturnsAsync(new Person { Id = 1, Name = "Test" });
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.UpdateAsync(request);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_WithValidRequest_ShouldReturnUpdateResponse()
        {
            var request = new PersonUpdateRequest { Id = 1, Name = "Updated" };
            var existingPerson = new Person { Id = 1, Name = "Old" };
            var updatedPerson = new Person { Id = 1, Name = "Updated" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.UpdateAsync(It.IsAny<Person>())).ReturnsAsync(updatedPerson);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _personService.UpdateAsync(request);

            result.Should().BeOfType<PersonUpdateResponse>();
            result.Id.Should().Be(1);
            result.Name.Should().Be("Updated");
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistingId_ShouldThrowException()
        {
            var request = new PersonUpdateRequest { Id = 999, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            Func<Task> act = () => _personService.UpdateAsync(request);

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*not found*");
        }

        [Fact]
        public async Task UpdateAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.UpdateAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        [Fact]
        public async Task UpdateAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            var request = new PersonUpdateRequest { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            Func<Task> act = () => _personService.UpdateAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Database error");
        }

        #endregion

        #region DisplayDeletePageAsync

        [Fact]
        public async Task DisplayDeletePageAsync_WithExistingId_ShouldReturnDisplayDeleteResponse()
        {
            var request = new PersonDisplayDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test Person" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayDeletePageAsync(request);

            result.Should().NotBeNull();
            result.Should().BeOfType<PersonDisplayDeleteResponse>();
        }

        [Fact]
        public async Task DisplayDeletePageAsync_WithExistingId_ShouldMapProperties()
        {
            var request = new PersonDisplayDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "John Doe", BirthDate = new DateTime(1990, 1, 1) };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayDeletePageAsync(request);

            result.Id.Should().Be(1);
            result.Name.Should().Be("John Doe");
            result.BirthDate.Should().Be(new DateTime(1990, 1, 1));
        }

        [Fact]
        public async Task DisplayDeletePageAsync_WithExistingId_ShouldCallRepositoryGetSingle()
        {
            var request = new PersonDisplayDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var _ = await _personService.DisplayDeletePageAsync(request);

            _mockPersonRepository.Verify(r => r.GetSingleorDefaultAsync(1), Times.Once);
        }

        [Fact]
        public async Task DisplayDeletePageAsync_WithNonExistingId_ShouldThrowException()
        {
            var request = new PersonDisplayDeleteRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            Func<Task> act = () => _personService.DisplayDeletePageAsync(request);

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*not found*");
        }

        [Fact]
        public async Task DisplayDeletePageAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.DisplayDeletePageAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        #endregion

        #region DeleteAsync

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldDeletePerson()
        {
            var request = new PersonDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _personService.DeleteAsync(request);

            result.Should().NotBeNull();
            result.Success.Should().BeTrue();
        }

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldCallRepositoryDelete()
        {
            var request = new PersonDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.DeleteAsync(request);

            _mockPersonRepository.Verify(r => r.DeleteAsync(1), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldCallSaveChanges()
        {
            var request = new PersonDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var _ = await _personService.DeleteAsync(request);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_WithExistingId_ShouldReturnSuccessResponse()
        {
            var request = new PersonDeleteRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);
            _mockPersonRepository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
            _mockUnitOfWork.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

            var result = await _personService.DeleteAsync(request);

            result.Should().BeOfType<PersonDeleteResponse>();
            result.Success.Should().BeTrue();
            result.Message.Should().Contain("successfully");
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistingId_ShouldReturnFailureResponse()
        {
            var request = new PersonDeleteRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            var result = await _personService.DeleteAsync(request);

            result.Should().BeOfType<PersonDeleteResponse>();
            result.Success.Should().BeFalse();
            result.Message.Should().Contain("not found");
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistingId_ShouldNotCallRepositoryDelete()
        {
            var request = new PersonDeleteRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            var _ = await _personService.DeleteAsync(request);

            _mockPersonRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WithNonExistingId_ShouldNotCallSaveChanges()
        {
            var request = new PersonDeleteRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            var _ = await _personService.DeleteAsync(request);

            _mockUnitOfWork.Verify(u => u.SaveChangesAsync(), Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.DeleteAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        [Fact]
        public async Task DeleteAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            var request = new PersonDeleteRequest { Id = 1 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            Func<Task> act = () => _personService.DeleteAsync(request);

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Database error");
        }

        #endregion

        #region DisplayInfoPageAsync

        [Fact]
        public async Task DisplayInfoPageAsync_WithExistingId_ShouldReturnDisplayInfoResponse()
        {
            var request = new PersonDisplayInfoRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test Person" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayInfoPageAsync(request);

            result.Should().NotBeNull();
            result.Should().BeOfType<PersonDisplayInfoResponse>();
        }

        [Fact]
        public async Task DisplayInfoPageAsync_WithExistingId_ShouldMapProperties()
        {
            var request = new PersonDisplayInfoRequest { Id = 1 };
            var existingPerson = new Person 
            { 
                Id = 1, 
                Name = "John Doe", 
                BirthDate = new DateTime(1990, 1, 1),
                DeathDate = new DateTime(2020, 1, 1),
                BirthPlace = "New York",
                Biography = "Test biography",
                PhotoUrl = "http://example.com/photo.jpg"
            };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var result = await _personService.DisplayInfoPageAsync(request);

            result.Id.Should().Be(1);
            result.Name.Should().Be("John Doe");
            result.BirthDate.Should().Be(new DateTime(1990, 1, 1));
            result.DeathDate.Should().Be(new DateTime(2020, 1, 1));
            result.BirthPlace.Should().Be("New York");
            result.Biography.Should().Be("Test biography");
            result.PhotoUrl.Should().Be("http://example.com/photo.jpg");
        }

        [Fact]
        public async Task DisplayInfoPageAsync_WithExistingId_ShouldCallRepositoryGetSingle()
        {
            var request = new PersonDisplayInfoRequest { Id = 1 };
            var existingPerson = new Person { Id = 1, Name = "Test" };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(1)).ReturnsAsync(existingPerson);

            var _ = await _personService.DisplayInfoPageAsync(request);

            _mockPersonRepository.Verify(r => r.GetSingleorDefaultAsync(1), Times.Once);
        }

        [Fact]
        public async Task DisplayInfoPageAsync_WithNonExistingId_ShouldThrowException()
        {
            var request = new PersonDisplayInfoRequest { Id = 999 };
            _mockPersonRepository.Setup(r => r.GetSingleorDefaultAsync(999)).ReturnsAsync((Person?)null);

            Func<Task> act = () => _personService.DisplayInfoPageAsync(request);

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*not found*");
        }

        [Fact]
        public async Task DisplayInfoPageAsync_WithNullRequest_ShouldThrowException()
        {
            Func<Task> act = () => _personService.DisplayInfoPageAsync(null!);

            await act.Should().ThrowAsync<ArgumentNullException>()
                .WithParameterName("request");
        }

        #endregion

        #region DisplayListPageAsync

        [Fact]
        public async Task DisplayListPageAsync_WithExistingPersons_ShouldReturnDisplayListResponse()
        {
            var persons = new List<Person>
            {
                new Person { Id = 1, Name = "John Doe" },
                new Person { Id = 2, Name = "Jane Smith" }
            };
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(persons);

            var result = await _personService.DisplayListPageAsync();

            result.Should().NotBeNull();
            result.Should().BeOfType<PersonDisplayListResponse>();
        }

        [Fact]
        public async Task DisplayListPageAsync_WithExistingPersons_ShouldMapProperties()
        {
            var persons = new List<Person>
            {
                new Person { Id = 1, Name = "John Doe", BirthDate = new DateTime(1990, 1, 1) },
                new Person { Id = 2, Name = "Jane Smith", BirthDate = new DateTime(1985, 5, 15) }
            };
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(persons);

            var result = await _personService.DisplayListPageAsync();

            result.Persons.Should().HaveCount(2);
            result.Persons.First().Id.Should().Be(1);
            result.Persons.First().Name.Should().Be("John Doe");
            result.Persons.Last().Id.Should().Be(2);
            result.Persons.Last().Name.Should().Be("Jane Smith");
        }

        [Fact]
        public async Task DisplayListPageAsync_WithExistingPersons_ShouldSetTotalCount()
        {
            var persons = new List<Person>
            {
                new Person { Id = 1, Name = "John Doe" },
                new Person { Id = 2, Name = "Jane Smith" },
                new Person { Id = 3, Name = "Bob Johnson" }
            };
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(persons);

            var result = await _personService.DisplayListPageAsync();

            result.TotalCount.Should().Be(3);
        }

        [Fact]
        public async Task DisplayListPageAsync_WithEmptyList_ShouldReturnEmptyResponse()
        {
            var emptyList = new List<Person>();
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(emptyList);

            var result = await _personService.DisplayListPageAsync();

            result.Should().NotBeNull();
            result.Persons.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
        }

        [Fact]
        public async Task DisplayListPageAsync_WithEmptyList_ShouldSetZeroTotalCount()
        {
            var emptyList = new List<Person>();
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(emptyList);

            var result = await _personService.DisplayListPageAsync();

            result.TotalCount.Should().Be(0);
        }

        [Fact]
        public async Task DisplayListPageAsync_ShouldCallRepositoryGetList()
        {
            var persons = new List<Person> { new Person { Id = 1, Name = "Test" } };
            _mockPersonRepository.Setup(r => r.GetListAsync()).ReturnsAsync(persons);

            var _ = await _personService.DisplayListPageAsync();

            _mockPersonRepository.Verify(r => r.GetListAsync(), Times.Once);
        }

        [Fact]
        public async Task DisplayListPageAsync_WhenRepositoryThrowsException_ShouldPropagateException()
        {
            _mockPersonRepository.Setup(r => r.GetListAsync())
                .ThrowsAsync(new InvalidOperationException("Database error"));

            Func<Task> act = () => _personService.DisplayListPageAsync();

            await act.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("Database error");
        }

        #endregion

        #region Валидация

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateAsync_WithInvalidName_ShouldThrowException(string name)
        {
            // TODO: Проверить исключение при невалидном имени
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateAsync_WithInvalidName_ShouldThrowException(string name)
        {
            // TODO: Проверить исключение при невалидном имени
        }

        [Fact]
        public async Task CreateAsync_WithFutureBirthDate_ShouldThrowException()
        {
            // TODO: Проверить исключение при будущей дате рождения
        }

        [Fact]
        public async Task UpdateAsync_WithFutureBirthDate_ShouldThrowException()
        {
            // TODO: Проверить исключение при будущей дате рождения
        }

        [Fact]
        public async Task CreateAsync_WithDeathDateBeforeBirthDate_ShouldThrowException()
        {
            // TODO: Проверить исключение при дате смерти раньше даты рождения
        }

        [Fact]
        public async Task UpdateAsync_WithDeathDateBeforeBirthDate_ShouldThrowException()
        {
            // TODO: Проверить исключение при дате смерти раньше даты рождения
        }

        #endregion

        #region Маппинг

        [Fact]
        public async Task CreateAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        [Fact]
        public async Task UpdateAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        [Fact]
        public async Task DisplayDeletePageAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        [Fact]
        public async Task DisplayInfoPageAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        [Fact]
        public async Task DisplayListPageAsync_ShouldMapAllPropertiesCorrectly()
        {
            // TODO: Проверить корректный маппинг всех свойств
        }

        #endregion

        #region UnitOfWork взаимодействие

        [Fact]
        public async Task CreateAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task UpdateAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task DeleteAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task DisplayUpdatePageAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task DisplayDeletePageAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task DisplayInfoPageAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        [Fact]
        public async Task DisplayListPageAsync_ShouldUseUnitOfWorkPersons()
        {
            // TODO: Проверить использование UnitOfWork.Persons
        }

        #endregion

        #region Обработка ошибок

        [Fact]
        public async Task Service_WithNullUnitOfWork_ShouldThrowException()
        {
            // TODO: Проверить исключение при null UnitOfWork
        }

        [Fact]
        public async Task CreateAsync_WhenUnitOfWorkThrowsException_ShouldPropagateException()
        {
            // TODO: Проверить передачу исключения от UnitOfWork
        }

        [Fact]
        public async Task UpdateAsync_WhenUnitOfWorkThrowsException_ShouldPropagateException()
        {
            // TODO: Проверить передачу исключения от UnitOfWork
        }

        [Fact]
        public async Task DeleteAsync_WhenUnitOfWorkThrowsException_ShouldPropagateException()
        {
            // TODO: Проверить передачу исключения от UnitOfWork
        }

        [Fact]
        public async Task DisplayMethods_WhenUnitOfWorkThrowsException_ShouldPropagateException()
        {
            // TODO: Проверить передачу исключения от UnitOfWork в Display методах
        }

        #endregion

        #region Асинхронность

        [Fact]
        public async Task AllMethods_ShouldBeAsync()
        {
            // TODO: Проверить асинхронность всех методов
        }

        [Fact]
        public async Task ConcurrentOperations_ShouldBeHandledCorrectly()
        {
            // TODO: Проверить обработку конкурентных операций
        }

        #endregion

        #region Интеграционные тесты

        [Fact]
        public async Task FullWorkflow_CreateUpdateDelete_ShouldWorkCorrectly()
        {
            // TODO: Проверить полный workflow: создание → обновление → удаление
        }

        [Fact]
        public async Task MultipleOperations_ShouldWorkIndependently()
        {
            // TODO: Проверить независимость множественных операций
        }

        [Fact]
        public async Task Service_ShouldHandleComplexScenarios()
        {
            // TODO: Проверить обработку сложных сценариев
        }

        #endregion
    }
}