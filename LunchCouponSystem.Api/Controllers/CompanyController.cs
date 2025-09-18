namespace LunchCouponSystem.Api.Controllers;

using LunchCouponSystem.Application.Abstractions.Services;
using LunchCouponSystem.Application.DTOs.CompanyDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _companyService;


    public CompanyController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
    {
        var result = await _companyService.GetAllAsync(pageNumber, pageSize);
        return StatusCode(result.StatusCode, result.Data);
    }


    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _companyService.GetByIdAsync(id);
        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CompanyCreateDto dto)
    {
        var result = await _companyService.CreateAsync(dto);
        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] CompanyDto dto)
    {
        var result = await _companyService.UpdateAsync(dto);
        return StatusCode(result.StatusCode, result.Data);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _companyService.DeleteAsync(id);
        return StatusCode(result.StatusCode, result.Data);
    }



}
