using BookStore.DTOs.Publisher;
using BookStore.Filters;
using BookStore.Mappers;
using BookStore.Models;
using BookStore.Repositories.AuthorPublisherRepository;
using BookStore.Repositories.PublisherRepository;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Services.PublisherServices
{
    public class PublisherService : IPublisherService
    {

        private readonly IPublisherRepo _repo;
        private readonly IAuthorPublisherRepo _authorPublisherRepo;

        public PublisherService(IPublisherRepo repo, IAuthorPublisherRepo authorPublisherRepo)
        {
            _repo = repo;
            _authorPublisherRepo = authorPublisherRepo;
        }

        public async Task<Response<PublisherDto>> Add(CreatePublisherDto dto)
        {
            if (await _repo.DublicateTitle(dto.Title))
            {
                return Result.Fail<PublisherDto>("Title is already exists");
            }

            var publisher = await _repo.AddAsync(dto.CreateToEntity());

            if (publisher == null)
            {
                return Result.Fail<PublisherDto>("Not Created");
            }

            return Result.Success<PublisherDto>(publisher.ToDto());
        }

        public async Task<Response<bool>> Delete(int id)
        {
            var result = await _repo.DeleteAsync(id);

            if (!result)
            {
                return Result.Fail<bool>("Publisher not found");
            }

            return Result.Success<bool>(result);
        }

        public async Task<Response<List<PublisherDto>>> GetAll(PublisherFilter filter)
        {
            var result = await _repo.GetAllAsync
                (
                    filter,
                    query => query.Include(x => x.AuthorPublishers)
                        .ThenInclude(ap => ap.Author)
                );

            if (result == null)
            {
                return Result.Fail<List<PublisherDto>>("Result not found");
            }

            return Result.Success<List<PublisherDto>>
                (
                    result?.Data?.Select(x => x.ToDto(includeAuthors: true)).ToList(),
                    result?.PageInfo
                );
        }

        public async Task<Response<PublisherDto>> GetById(int id)
        {
            var publisher = await _repo.GetByIdAsync
                (
                    id,
                    query => query.Include(x => x.AuthorPublishers)
                        .ThenInclude(ap => ap.Author)
                );

            if (publisher == null)
            {
                return Result.Fail<PublisherDto>("Publisher not found");
            }

            return Result.Success<PublisherDto>(publisher.ToDto(includeAuthors : true));
        }

        public async Task<Response<bool>> Update(UpdatePublisherDto dto)
        {
            bool result = await _repo.UpdateAsync(dto);

            if (!result)
            {
                return Result.Fail<bool>("Publisher not found");
            }

            return Result.Success<bool>(result);
        }

        public async Task<Response<bool>> AddAuthors(List<int> authorIds, int publisherId)
        {
            var result = await _authorPublisherRepo.AddAuthorsToPublisher(authorIds, publisherId);

            if (!result)
            {
                return Result.Fail<bool>("Dublicate");
            }

            return Result.Success<bool>(result);
        }

        public async Task<Response<bool>> RemoveAuthors(List<int> authorIds, int publisherId)
        {
            var result = await _authorPublisherRepo.RemoveAuthorsFromPublisher(authorIds, publisherId);

            if (!result)
            {
                return Result.Fail<bool>("Items not found");
            }

            return Result.Success<bool>(result);
        }
    }
}
