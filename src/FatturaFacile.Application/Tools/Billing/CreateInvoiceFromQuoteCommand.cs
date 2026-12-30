// <copyright file="CreateInvoiceFromQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Makes a draft invoice of a saved quote and marks the quote as accepted.</summary>
/// <param name="QuoteId">The draft of the quote.</param>
/// <param name="Input">The date of the invoice.</param>
public sealed record CreateInvoiceFromQuoteCommand(Guid QuoteId, CreateInvoiceFromQuoteInput Input) : ICommand<ToolDocumentDto>;
