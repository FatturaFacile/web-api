// <copyright file="QuoteSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.AiCognitive;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Creates the draft sales quote of an approved quote suggestion through the sales command the rest of the API uses (Laravel
/// "ErpDraftExecutor", quote branch). The quote is dated today, and the currency is the one of the proposal or the euro.
/// </summary>
/// <param name="dispatcher">The dispatcher of the draft commands.</param>
/// <param name="clock">The clock.</param>
public sealed class QuoteSuggestionExecutor(DraftDispatcher dispatcher, IDateTimeProvider clock) : ISuggestionExecutor
{
    /// <summary>The type of the record that is created.</summary>
    public const string EntityType = "quotes";

    /// <summary>The currency of a proposal that states none.</summary>
    public const string DefaultCurrency = "EUR";

    /// <summary>The most lines of a quote.</summary>
    public const int MaxLines = 50;

    /// <inheritdoc/>
    public bool Supports(string kind) => string.Equals(kind, SuggestionKinds.SalesQuote, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExecuteCoreAsync(payload, cancellationToken);
    }

    private async Task<SuggestionOutcome> ExecuteCoreAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        var reader = new DraftReader(payload);
        var contactId = reader.RequiredGuid("contact_id");
        var currency = reader.Currency("currency");
        var validUntil = reader.Day("valid_until");
        var notes = reader.Text("notes", 2000);
        var lines = reader.Lines("items", "quantity", MaxLines);
        reader.Complete();
        IReadOnlyList<QuoteLineInput> items =
        [
            .. lines.Select(l => new QuoteLineInput(
                ProductId: null,
                l.Description,
                l.Quantity,
                l.UnitPrice,
                l.TaxRate,
                DiscountPercentage: null,
                CostPrice: null,
                LaborCost: null,
                ConfigurationSnapshot: null,
                IsOptional: null,
                IsSelected: null)),
        ];
        var command = new SaveQuoteCommand
        {
            ContactId = new Optional<Guid?>(contactId),
            Date = new Optional<DateOnly?>(DateOnly.FromDateTime(clock.UtcNow)),
            Currency = new Optional<string?>(currency ?? DefaultCurrency),
            ValidUntil = new Optional<DateOnly?>(validUntil),
            Notes = new Optional<string?>(notes),
            Items = new Optional<IReadOnlyList<QuoteLineInput>?>(items),
        };
        var quote = await dispatcher.CreateAsync(command, cancellationToken).ConfigureAwait(false);
        return new SuggestionOutcome(EntityType, quote.Id);
    }
}
