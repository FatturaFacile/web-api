// <copyright file="HumanResourcesMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Employees;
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
        _ = CreateMap<Department, DepartmentDto>();
        _ = CreateMap<Position, PositionDto>();
    }
}
