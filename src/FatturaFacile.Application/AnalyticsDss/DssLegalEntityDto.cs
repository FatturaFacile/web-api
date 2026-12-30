// <copyright file="DssLegalEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A legal entity that can be selected.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Currency">The functional currency.</param>
public sealed record DssLegalEntityDto(Guid Id, string Name, string Currency);
