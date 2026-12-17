// <copyright file="HumanResourcesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.HumanResources.Contracts;
using FatturaFacile.Application.HumanResources.Employees;
using FatturaFacile.Application.HumanResources.Lifecycle;
using FatturaFacile.Application.HumanResources.Organization;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.Mapping;

/// <summary>The human resources mappings.</summary>
public sealed class HumanResourcesMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HumanResourcesMappingProfile"/> class.</summary>
    public HumanResourcesMappingProfile()
    {
        _ = CreateMap<Employee, EmployeeDto>()
            .ForMember(d => d.StatusPeriod, o => o.MapFrom(s => new EmployeeStatusPeriodDto(s.StatusStartedOn, s.StatusEndsOn, s.StatusReason, s.StatusPrevious)));
        _ = CreateMap<EmployeeLifecycleEvent, EmployeeLifecycleEventDto>();
        _ = CreateMap<ContractSalaryComponent, SalaryComponentDto>();
        _ = CreateMap<EmploymentContract, EmploymentContractDto>()
            .ForMember(d => d.Terms, o => o.MapFrom(s => Parse(s.Terms)))
            .ForMember(d => d.SalaryComponents, o => o.Ignore());
        _ = CreateMap<Department, DepartmentDto>();
        _ = CreateMap<Position, PositionDto>();
    }

    private static JsonElement? Parse(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
