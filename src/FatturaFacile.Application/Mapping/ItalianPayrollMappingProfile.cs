// <copyright file="ItalianPayrollMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Domain.ItalianPayroll;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the Italian payroll entities to their views.</summary>
public sealed class ItalianPayrollMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ItalianPayrollMappingProfile"/> class.</summary>
    public ItalianPayrollMappingProfile()
    {
        _ = CreateMap<ItalianPayrollPeriod, ItalianPayrollPeriodDto>()
            .ForMember(d => d.ValidationReport, o => o.MapFrom(s => ItalianPayrollJson.Read(s.ValidationReportJson)))
            .ForMember(d => d.AccountingImported, o => o.Ignore());
    }
}
