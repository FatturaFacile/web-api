// <copyright file="ReconciliationSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Links a bank statement line to the invoice a reviewer (or a very confident match) chose (Laravel "ReconciliationExecutor"). Only the
/// link is written: the registration of the payment on the invoice stays an accountant action, so a partial or grouped payment is
/// never closed by a guess. The payload names the line as "bank_transaction_id" and the invoice as "invoice_id".
/// </summary>
/// <param name="lines">The bank statement lines.</param>
/// <param name="invoices">The invoices.</param>
public sealed class ReconciliationSuggestionExecutor(IRepository<BankStatementLine> lines, IRepository<Invoice> invoices) : ISuggestionExecutor
{
    /// <summary>The type of the record the match is written to.</summary>
    public const string EntityType = "bank_transactions";

    /// <inheritdoc/>
    public bool Supports(string kind) => string.Equals(kind, SuggestionKinds.ReconciliationMatch, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExecuteCoreAsync(payload, cancellationToken);
    }

    private static Guid? IdOf(JsonNode? node) =>
        node is JsonValue value && value.TryGetValue<string>(out var text) && Guid.TryParse(text, out var id) ? id : null;

    private async Task<SuggestionOutcome> ExecuteCoreAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        var lineId = IdOf(payload["bank_transaction_id"]);
        var invoiceId = IdOf(payload["invoice_id"]);
        var line = lineId is { } wantedLine ? await lines.GetByIdAsync(wantedLine, cancellationToken).ConfigureAwait(false) : null;
        var invoice = invoiceId is { } wantedInvoice ? await invoices.GetByIdAsync(wantedInvoice, cancellationToken).ConfigureAwait(false) : null;
        if (line is null || invoice is null)
        {
            throw AiCognitiveErrors.GoneMatch();
        }

        if (line.Reconciled)
        {
            throw AiCognitiveErrors.AlreadyMatched();
        }

        line.MatchDocument(BankingVocabulary.InvoiceMatch, invoice.Id, line.Amount, notes: null);
        lines.Update(line);
        return new SuggestionOutcome(EntityType, line.Id);
    }
}
