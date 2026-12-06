// <copyright file="StatementDispatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The answer to a request to e-mail a statement.
/// </summary>
/// <param name="Id">The dispatch identifier.</param>
/// <param name="Status">"queued".</param>
/// <param name="Recipient">The e-mail address.</param>
public sealed record StatementDispatchDto(
    Guid Id,
    string Status,
    string Recipient);
