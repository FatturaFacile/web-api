// <copyright file="RunTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The translated wording of the recharge invoices.</summary>
/// <param name="translator">The translator.</param>
public sealed class RunTexts(ITranslator translator)
{
    private const string Prefix = "transferPricing.invoice.";

    /// <summary>Builds the lines of the invoice of an agreement: eligible base, pass-through costs and mark-up.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="figures">The figures of the agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines that are not zero.</returns>
    public Task<IReadOnlyList<RunInvoiceItemDto>> ItemsAsync(TransferPricingAgreement agreement, RunFigures figures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(figures);
        return ItemsCoreAsync(agreement, figures, cancellationToken);
    }

    /// <summary>Builds the note of an invoice of a run.</summary>
    /// <param name="runCode">The run.</param>
    /// <param name="contract">The contract code.</param>
    /// <param name="dossier">The reference of the benefit test dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The note.</returns>
    public Task<string> ReferenceAsync(string runCode, string contract, string dossier, CancellationToken cancellationToken) =>
        TextAsync(Prefix + "reference", "Allocation :run, contract :contract. Benefit test dossier ref. :dossier", cancellationToken, ("run", runCode), ("contract", contract), ("dossier", dossier));

    /// <summary>Builds the description of a year-end true-down.</summary>
    /// <param name="contract">The contract code.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<string> TrueDownAsync(string contract, int year, CancellationToken cancellationToken) =>
        TextAsync(Prefix + "true_down", "Year-end true-down (contract :contract, fiscal year :year)", cancellationToken, ("contract", contract), ("year", year));

    private async Task<IReadOnlyList<RunInvoiceItemDto>> ItemsCoreAsync(TransferPricingAgreement agreement, RunFigures figures, CancellationToken cancellationToken)
    {
        var category = await TextAsync("transferPricing.category." + agreement.ServiceCategory, agreement.ServiceCategory, cancellationToken).ConfigureAwait(false);
        var percentage = RunAmounts.Format(agreement.MarkupPercentage);
        var items = new List<RunInvoiceItemDto>();
        foreach (var (kind, key, fallback, amount) in new[]
        {
            ("eligible", "cost_base", "Intra-group services :category: recharged costs (contract :contract)", figures.Eligible),
            ("passthrough", "pass_through", "Intra-group services :category: third-party costs recharged at cost (contract :contract)", figures.PassThrough),
            ("markup", "markup", "Cost plus mark-up :pct% (contract :contract)", figures.Markup),
        })
        {
            if (amount != 0m)
            {
                var text = await TextAsync(Prefix + key, fallback, cancellationToken, ("category", category), ("contract", agreement.ContractCode), ("pct", percentage)).ConfigureAwait(false);
                items.Add(new RunInvoiceItemDto(kind, text, RunAmounts.Format(amount)));
            }
        }

        return items;
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken, params (string Name, object? Value)[] parameters)
    {
        var values = parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
        return await translator.TranslateAsync(key, locale: null, values, cancellationToken).ConfigureAwait(false) ?? fallback;
    }
}
