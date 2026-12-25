// <copyright file="DssCounterpartyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The customer or supplier of a record.</summary>
/// <param name="Id">The contact.</param>
/// <param name="Name">The name; null when the contact cannot be read.</param>
public sealed record DssCounterpartyDto(Guid Id, string? Name);
