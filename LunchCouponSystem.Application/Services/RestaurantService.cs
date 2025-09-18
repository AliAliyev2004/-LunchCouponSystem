using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.RestaurantDTOs;
using LunchCouponSystem.Application.Security;
using LunchCouponSystem.Application.Validations.RestaurantsValidations;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces;
using Mapster;

namespace LunchCouponSystem.Application.Services;
public class RestaurantService : IRestaurantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserContext _userContext;

    public RestaurantService(IUnitOfWork unitOfWork, IUserContext userContext)
    {
        _unitOfWork = unitOfWork;
        _userContext = userContext;
    }

    public async Task<ResultPagination<RestaurantDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var restaurants = await _unitOfWork.Restaurants.GetAllAsync();
        var totalCount = restaurants.Count;

        var pagedRestaurants = restaurants
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = pagedRestaurants.Adapt<IReadOnlyCollection<RestaurantDto>>();

        return ResultPagination<RestaurantDto>.Success(dtos, totalCount, pageNumber, pageSize);
    }
    public async Task<Result<RestaurantDto>> GetByIdAsync(int id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
            return Result<RestaurantDto>.Failure("Restaurant not found", 404);

        var dto = restaurant.Adapt<RestaurantDto>();
        return Result<RestaurantDto>.Success(dto);
    }
    public async Task<Result<RestaurantDto>> CreateAsync(RestaurantCreateDto dto)
    {
        var validator = new RestaurantCreateDtoValidator();
        var validationResult = validator.Validate(dto);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToArray();
            return Result<RestaurantDto>.Failure(errors, 400);
        }

        var exists = await _unitOfWork.Restaurants.GetByNameAsync(dto.Name);
        if (exists is not null)
            return Result<RestaurantDto>.Failure("Restaurant with this name already exists", 400);

        var restaurant = dto.Adapt<Restaurant>();
        restaurant.CreatedDate = DateTime.UtcNow;

        await _unitOfWork.Restaurants.AddAsync(restaurant);
        await _unitOfWork.CommitAsync();

        var resultDto = restaurant.Adapt<RestaurantDto>();
        return Result<RestaurantDto>.Success(resultDto, 201);
    }
    public async Task<Result<RestaurantDto>> UpdateAsync(RestaurantDto dto)
    {
        var validator = new RestaurantDtoValidator();
        var validationResult = validator.Validate(dto);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToArray();
            return Result<RestaurantDto>.Failure(errors, 400);
        }

        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(dto.Id);
        if (restaurant is null)
            return Result<RestaurantDto>.Failure("Restaurant not found", 404);

        restaurant.Name = dto.Name;
        restaurant.Location = dto.Location;
        restaurant.UpdatedDate = DateTime.UtcNow;

        await _unitOfWork.Restaurants.UpdateAsync(restaurant);
        await _unitOfWork.CommitAsync();
        var resultDto = restaurant.Adapt<RestaurantDto>();
        return Result<RestaurantDto>.Success(resultDto);
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        var restaurant = await _unitOfWork.Restaurants.GetByIdAsync(id);
        if (restaurant is null)
            return Result<string>.Failure("Restaurant not found", 404);

        await _unitOfWork.Restaurants.DeleteAsync(id);
        await _unitOfWork.CommitAsync();
        return Result<string>.Success("Restaurant deleted successfully");
    }

    public async Task<ResultPagination<RestaurantDto>> GetAllRestaurantsByCompanyAsync(int pageNumber, int pageSize)
    {
        if (!_userContext.CompanyId.HasValue)
        {
            throw new UnauthorizedAccessException("CompanyId not available");
        }

        var restaurants = await _unitOfWork.Restaurants.GetAllRestaurantsByCompanyAsync(_userContext.CompanyId.Value);

        var totalCount = restaurants.Count();
        var paginatedRestaurants = restaurants
            .Skip((pageNumber - 1) * pageSize)  
            .Take(pageSize)  
            .ToList();  

        var restaurantDtos = paginatedRestaurants.Adapt<List<RestaurantDto>>();

        return ResultPagination<RestaurantDto>.Success(restaurantDtos, totalCount, pageNumber, pageSize);
    }
}
