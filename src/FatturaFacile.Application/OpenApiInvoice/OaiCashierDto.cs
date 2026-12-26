// <copyright file="OaiCashierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>A cashier.</summary>
public sealed record OaiCashierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the identifier at the service.</summary>
    public string RemoteId { get; init; } = string.Empty;

    /// <summary>Gets the fiscal identifier.</summary>
    public string? FiscalId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the e-mail.</summary>
    public string Email { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }
}
