using Repositories.Api;
using Services.Models;

namespace Services.Api
{
    public interface IPersonService
    {
        Task<PersonDisplayCreateResponse> DisplayCreatePageAsync();
        Task<PersonCreateResponse> CreateAsync(PersonCreateRequest request);
        
        Task<PersonDisplayUpdateResponse> DisplayUpdatePageAsync(PersonDisplayUpdateRequest request);
        Task<PersonUpdateResponse> UpdateAsync(PersonUpdateRequest request);
        
        Task<PersonDisplayDeleteResponse> DisplayDeletePageAsync(PersonDisplayDeleteRequest request);
        Task<PersonDeleteResponse> DeleteAsync(PersonDeleteRequest request);
        
        Task<PersonDisplayInfoResponse> DisplayInfoPageAsync(PersonDisplayInfoRequest request);
        Task<PersonDisplayListResponse> DisplayListPageAsync();
    }

    public class PersonService : IPersonService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PersonService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<PersonDisplayCreateResponse> DisplayCreatePageAsync()
        {
            return Task.FromResult(new PersonDisplayCreateResponse
            {
                GeneratedAt = DateTime.UtcNow
            });
        }

        public async Task<PersonCreateResponse> CreateAsync(PersonCreateRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            if (string.IsNullOrWhiteSpace(request.Name))
                throw new ArgumentException("Name cannot be null or empty", nameof(request));

            var model = _unitOfWork.Persons.GetNew();
            model.Name = request.Name;
            model.BirthDate = request.BirthDate;
            model.DeathDate = request.DeathDate;
            model.BirthPlace = request.BirthPlace;
            model.Biography = request.Biography;
            model.PhotoUrl = request.PhotoUrl;

            var createdModel = await _unitOfWork.Persons.CreateAsync(model);
            await _unitOfWork.SaveChangesAsync();

            return new PersonCreateResponse
            {
                Id = createdModel.Id,
                Name = createdModel.Name,
                BirthDate = createdModel.BirthDate,
                DeathDate = createdModel.DeathDate,
                BirthPlace = createdModel.BirthPlace,
                Biography = createdModel.Biography,
                PhotoUrl = createdModel.PhotoUrl,
                CreatedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonDisplayUpdateResponse> DisplayUpdatePageAsync(PersonDisplayUpdateRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var model = await _unitOfWork.Persons.GetSingleorDefaultAsync(request.Id);
            if (model == null)
                throw new ArgumentException($"Person with ID {request.Id} not found");

            return new PersonDisplayUpdateResponse
            {
                Id = model.Id,
                Name = model.Name,
                BirthDate = model.BirthDate,
                DeathDate = model.DeathDate,
                BirthPlace = model.BirthPlace,
                Biography = model.Biography,
                PhotoUrl = model.PhotoUrl,
                RetrievedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonUpdateResponse> UpdateAsync(PersonUpdateRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var model = await _unitOfWork.Persons.GetSingleorDefaultAsync(request.Id);
            if (model == null)
                throw new ArgumentException($"Person with ID {request.Id} not found");

            model.Name = request.Name;
            model.BirthDate = request.BirthDate;
            model.DeathDate = request.DeathDate;
            model.BirthPlace = request.BirthPlace;
            model.Biography = request.Biography;
            model.PhotoUrl = request.PhotoUrl;

            var updatedModel = await _unitOfWork.Persons.UpdateAsync(model);
            await _unitOfWork.SaveChangesAsync();

            return new PersonUpdateResponse
            {
                Id = updatedModel.Id,
                Name = updatedModel.Name,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonDisplayDeleteResponse> DisplayDeletePageAsync(PersonDisplayDeleteRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var model = await _unitOfWork.Persons.GetSingleorDefaultAsync(request.Id);
            if (model == null)
                throw new ArgumentException($"Person with ID {request.Id} not found");

            return new PersonDisplayDeleteResponse
            {
                Id = model.Id,
                Name = model.Name,
                BirthDate = model.BirthDate,
                DeathDate = model.DeathDate,
                BirthPlace = model.BirthPlace,
                RetrievedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonDeleteResponse> DeleteAsync(PersonDeleteRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var model = await _unitOfWork.Persons.GetSingleorDefaultAsync(request.Id);
            if (model == null)
            {
                return new PersonDeleteResponse
                {
                    Id = request.Id,
                    Success = false,
                    Message = "Person not found",
                    DeletedAt = DateTime.UtcNow
                };
            }

            var result = await _unitOfWork.Persons.DeleteAsync(request.Id);
            if (result)
            {
                await _unitOfWork.SaveChangesAsync();
            }

            return new PersonDeleteResponse
            {
                Id = request.Id,
                Success = result,
                Message = result ? "Person deleted successfully" : "Failed to delete person",
                DeletedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonDisplayInfoResponse> DisplayInfoPageAsync(PersonDisplayInfoRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var model = await _unitOfWork.Persons.GetSingleorDefaultAsync(request.Id);
            if (model == null)
                throw new ArgumentException($"Person with ID {request.Id} not found");

            return new PersonDisplayInfoResponse
            {
                Id = model.Id,
                Name = model.Name,
                BirthDate = model.BirthDate,
                DeathDate = model.DeathDate,
                BirthPlace = model.BirthPlace,
                Biography = model.Biography,
                PhotoUrl = model.PhotoUrl,
                RetrievedAt = DateTime.UtcNow
            };
        }

        public async Task<PersonDisplayListResponse> DisplayListPageAsync()
        {
            var models = await _unitOfWork.Persons.GetListAsync();
            var persons = models.Select(model => new PersonDisplayListModel
            {
                Id = model.Id,
                Name = model.Name,
                BirthDate = model.BirthDate,
                DeathDate = model.DeathDate,
                BirthPlace = model.BirthPlace,
                PhotoUrl = model.PhotoUrl
            }).ToList();

            return new PersonDisplayListResponse
            {
                Persons = persons,
                TotalCount = persons.Count,
                RetrievedAt = DateTime.UtcNow
            };
        }

    }
}
