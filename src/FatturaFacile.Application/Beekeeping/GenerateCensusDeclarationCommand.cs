// <copyright file="GenerateCensusDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Generates, or rebuilds while still a draft, the census declaration of a year and country.
/// </summary>
/// <param name="CensusYear">The census year.</param>
/// <param name="Country">The country.</param>
public sealed record GenerateCensusDeclarationCommand(int? CensusYear, string? Country) : IRequest<CensusDeclarationDto>;
