// <copyright file="CreatePublicInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Creates a draft invoice or proforma: nothing is issued or sent to SDI.</summary>
/// <param name="ClientId">The customer.</param>
/// <param name="InvoiceType">standard (default) or proforma.</param>
/// <param name="Date">The date, today by default.</param>
/// <param name="DueDate">The due date, 30 days from today by default.</param>
/// <param name="Currency">The currency, EUR by default.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Lines">The lines.</param>
public sealed record CreatePublicInvoiceCommand(
    Guid? ClientId,
    string? InvoiceType,
    DateOnly? Date,
    DateOnly? DueDate,
    string? Currency,
    string? Notes,
    IReadOnlyList<PublicInvoiceLineInput>? Lines) : ICommand<PublicInvoiceDto>, ITransactionalRequest;
