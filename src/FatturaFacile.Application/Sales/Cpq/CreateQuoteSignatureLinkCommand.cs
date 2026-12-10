// <copyright file="CreateQuoteSignatureLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Creates a secure, time-limited link for the customer to review a quote in a chosen language and sign it online.
/// </summary>
/// <param name="QuoteId">The quote.</param>
/// <param name="Locale">The two-letter language of the link.</param>
/// <param name="ValidityHours">The validity in hours, 168 when null.</param>
public sealed record CreateQuoteSignatureLinkCommand(Guid QuoteId, string? Locale, int? ValidityHours) : ICommand<QuoteSignatureLinkDto>, ITransactionalRequest;
