// <copyright file="EvaluateCustomsOriginCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Evaluates the preferential origin of an invoice; it is stored only when asked to.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
public sealed record EvaluateCustomsOriginCommand(Guid InvoiceId) : ICommand<CustomsOriginDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the language of the declaration; the language of the request when absent.
    /// </summary>
    public string? Locale { get; init; }

    /// <summary>
    /// Gets the exporter authorization number to use instead of the one of the company.
    /// </summary>
    public string? CustomsAuthNumber { get; init; }

    /// <summary>
    /// Gets a value indicating whether the outcome is stored on the invoice.
    /// </summary>
    public bool Apply { get; init; }
}
