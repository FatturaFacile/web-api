// <copyright file="HealthExpenseMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HealthExpenses;
using FatturaFacile.Domain.HealthExpenses;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the health expense entities. The protected fiscal codes have no destination member.</summary>
public sealed class HealthExpenseMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="HealthExpenseMappingProfile"/> class.</summary>
    public HealthExpenseMappingProfile()
    {
        _ = CreateMap<HealthExpenseSetting, HealthExpenseSettingDto>();
        _ = CreateMap<HealthExpense, HealthExpenseDto>()
            .ForMember(d => d.TransmissionStatus, o => o.MapFrom(s => s.PatientOpposition ? HealthExpenseTransmissionStatuses.Opposed : HealthExpenseTransmissionStatuses.Pending));
    }
}
