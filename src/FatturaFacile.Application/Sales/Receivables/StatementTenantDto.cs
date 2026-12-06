// <copyright file="StatementTenantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The company that issues a statement.
/// </summary>
/// <param name="Id">The tenant.</param>
/// <param name="Name">The legal name.</param>
public sealed record StatementTenantDto(
    Guid? Id,
    string Name);
