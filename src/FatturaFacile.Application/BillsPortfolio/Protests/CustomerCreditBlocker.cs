// <copyright file="CustomerCreditBlocker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>
/// Blocks the commercial credit of the customer of an unpaid or protested effect (Laravel "BlockCustomerCreditOnReturn").
/// </summary>
/// <param name="profiles">The credit profiles.</param>
/// <param name="translator">The translator.</param>
public sealed class CustomerCreditBlocker(CreditProfiles profiles, ITranslator translator)
{
    /// <summary>Puts the customer on hold.</summary>
    /// <param name="dossier">The case.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the customer is on hold.</returns>
    public Task BlockAsync(ProtestDossier dossier, Guid customerId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return BlockCoreAsync(dossier, customerId, cancellationToken);
    }

    private async Task BlockCoreAsync(ProtestDossier dossier, Guid customerId, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetOrCreateAsync(customerId, cancellationToken).ConfigureAwait(false);
        var kind = await translator.TranslateAsync("bills_portfolio.dossier_kinds." + dossier.Kind, cancellationToken: cancellationToken).ConfigureAwait(false) ?? dossier.Kind;
        var amount = dossier.NominalAmount.ToString("0.00", CultureInfo.InvariantCulture);
        var date = dossier.EventDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = kind, ["amount"] = amount, ["date"] = date };
        var reason = await translator.TranslateAsync("bills_portfolio.messages.credit_hold_reason", parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? $"{kind} of an effect of {amount} on {date}: commercial credit blocked.";
        profile.SetHold(hold: true, reason);
        await profiles.SaveAsync(profile, cancellationToken).ConfigureAwait(false);
        dossier.RecordCreditBlock();
    }
}
