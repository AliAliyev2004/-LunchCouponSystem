using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using LunchCouponSystem.Application.Validations.CompaniesValidations;
using LunchCouponSystem.Common.GlobalResponses.Generics;
using LunchCouponSystem.Domain.Entities;
using LunchCouponSystem.Domain.Interfaces;
using Mapster;

namespace LunchCouponSystem.Application.Services;

public class CompanyService : ICompanyService
{
    private readonly IUnitOfWork _unitOfWork;

    public CompanyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResultPagination<CompanyDto>> GetAllAsync(int pageNumber, int pageSize)
    {
        var companies = await _unitOfWork.Companies.GetAllAsync(); 
        var totalCount = companies.Count;

        var pagedCompanies = companies
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var dtos = pagedCompanies.Adapt<List<CompanyDto>>();

        return ResultPagination<CompanyDto>.Success(dtos, totalCount, pageNumber, pageSize);
    }


    public async Task<Result<CompanyDto>> GetByIdAsync(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null)
            return Result<CompanyDto>.Failure("Company not found", 404);

        var dto = company.Adapt<CompanyDto>();
        return Result<CompanyDto>.Success(dto);
    }

    public async Task<Result<CompanyDto>> CreateAsync(CompanyCreateDto dto)
    {
        var validator = new CompanyCreateDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<CompanyDto>.Failure(errors, 400);
        }

        var exists = await _unitOfWork.Companies.GetByNameAsync(dto.Name);
        if (exists != null)
            return Result<CompanyDto>.Failure("Company with this name already exists", 400);

        var company = dto.Adapt<Company>();
        company.CreatedDate = DateTime.UtcNow;

        await _unitOfWork.Companies.AddAsync(company);
        await _unitOfWork.CommitAsync();
        var resultDto = company.Adapt<CompanyDto>();
        return Result<CompanyDto>.Success(resultDto, 201);
    }

    public async Task<Result<CompanyDto>> UpdateAsync(CompanyDto dto)
    {
        var validator = new CompanyDtoValidator();
        var validationResult = validator.Validate(dto);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<CompanyDto>.Failure(errors, 400);
        }

        var company = await _unitOfWork.Companies.GetByIdAsync(dto.Id);
        if (company == null)
            return Result<CompanyDto>.Failure("Company not found", 404);

        company.Name = dto.Name;
        company.UpdatedDate = DateTime.UtcNow;

        await _unitOfWork.Companies.UpdateAsync(company);
        await _unitOfWork.CommitAsync();

        var resultDto = company.Adapt<CompanyDto>();
        return Result<CompanyDto>.Success(resultDto);
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        var company = await _unitOfWork.Companies.GetByIdAsync(id);
        if (company == null)
            return Result<string>.Failure("Company not found", 404);

        await _unitOfWork.Companies.DeleteAsync(company);
        await _unitOfWork.CommitAsync();
        return Result<string>.Success("Company deleted successfully");
    }
}
