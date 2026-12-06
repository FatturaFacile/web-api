// <copyright file="StatementCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The customer of a statement.
/// </summary>
/// <param name="Id">The customer.</param>
/// <param name="Name">The name.</param>
/// <param name="Email">The e-mail address.</param>
public sealed record StatementCustomerDto(
    Guid Id,
    string Name,
    string? Email);
