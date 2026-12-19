// <copyright file="ExpenseMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the expense management entities.</summary>
public sealed class ExpenseMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="ExpenseMappingProfile"/> class.</summary>
    public ExpenseMappingProfile()
    {
        _ = CreateMap<ExpenseAciVehicleRate, ExpenseAciRateDto>();
        _ = CreateMap<ExpenseCardAccount, ExpenseCardAccountDto>();
    }
}
