// <copyright file="QuoteConversionOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The document created from a quote.
/// </summary>
/// <param name="DocumentId">The identifier of the created sales order, delivery note or invoice.</param>
/// <param name="Document">The created document as the API of its own slice exposes it.</param>
public sealed record QuoteConversionOutcome(Guid DocumentId, JsonElement Document);
