// <copyright file="CompanyOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A company of the tenant.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The country.</param>
/// <param name="Currency">The currency.</param>
public sealed record CompanyOptionDto(Guid Id, string Name, string Country, string Currency);
