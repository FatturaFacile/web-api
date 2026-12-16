// <copyright file="HistoryCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>The customer the history is about.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The country.</param>
/// <param name="Pec">The certified e-mail address.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record HistoryCustomerDto(Guid Id, string Name, string Country, string? Pec, string? Email);
