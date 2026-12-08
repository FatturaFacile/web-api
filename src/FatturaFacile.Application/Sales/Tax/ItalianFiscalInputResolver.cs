// <copyright file="ItalianFiscalInputResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// Builds the calculator input from the request and the tenant defaults. The default withholding is skipped under the
/// flat-rate regime.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="enasarco">The ENASARCO figures.</param>
/// <param name="clock">The clock.</param>
public sealed class ItalianFiscalInputResolver(
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    EnasarcoYearService enasarco,
    IDateTimeProvider clock)
{
    /// <summary>Resolves the input of a validated request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The input.</returns>
    public Task<ItalianFiscalInput> ResolveAsync(PreviewItalianFiscalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ResolveCoreAsync(request, cancellationToken);
    }

    private static ItalianFiscalFund? ToFund(FiscalPreviewFund? fund) => fund is null
        ? null
        : new ItalianFiscalFund(
            (fund.Type ?? ItalianFiscalCatalog.DefaultFundType).ToUpperInvariant(),
            fund.Percent ?? 0m,
            fund.VatRate,
            fund.Nature?.ToUpperInvariant(),
            fund.WithholdingApplies == true);

    private static ItalianFiscalWithholding? ToWithholding(FiscalPreviewWithholding? withholding) => withholding is null
        ? null
        : new ItalianFiscalWithholding(
            (withholding.Type ?? ItalianFiscalCatalog.DefaultWithholdingType).ToUpperInvariant(),
            (withholding.Reason ?? ItalianFiscalCatalog.DefaultWithholdingReason).ToUpperInvariant(),
            withholding.Rate ?? 0m,
            withholding.TaxablePercent ?? 100m,
            withholding.IncludesFund == true);

    private async Task<ItalianFiscalInput> ResolveCoreAsync(PreviewItalianFiscalQuery request, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId.GetValueOrDefault(), cancellationToken).ConfigureAwait(false);
        var preferences = TenantFiscalPreferences.From(tenant);
        var flatRate = string.Equals(preferences.Regime, ItalianFiscalCatalog.FlatRateRegime, StringComparison.Ordinal);
        var payability = (request.VatPayability ?? "I").ToUpperInvariant();
        var lines = (request.Items ?? []).Select(i => new ItalianFiscalLine(
            i.Quantity ?? 1m,
            i.UnitPrice ?? 0m,
            i.TaxRate ?? 0m,
            i.DiscountPercentage ?? 0m,
            i.Nature?.ToUpperInvariant(),
            i.WithholdingApplies ?? true,
            i.FundApplies ?? true));
        var fund = request.Fund.HasValue ? ToFund(request.Fund.Value) : preferences.DefaultFund;
        var defaultWithholding = flatRate ? null : preferences.DefaultWithholding;

        return new ItalianFiscalInput([.. lines])
        {
            Regime = preferences.Regime,
            SplitPayment = request.SplitPayment == true || string.Equals(payability, "S", StringComparison.Ordinal),
            ReverseCharge = request.ReverseCharge == true,
            Fund = fund,
            Withholding = request.Withholding.HasValue ? ToWithholding(request.Withholding.Value) : defaultWithholding,
            Enasarco = await EnasarcoAsync(request, preferences, cancellationToken).ConfigureAwait(false),
            StampDutyChargedToCustomer = request.StampDutyChargedToCustomer ?? preferences.StampDutyChargedToCustomer,
            VatPayability = payability,
        };
    }

    private async Task<ItalianFiscalEnasarco?> EnasarcoAsync(PreviewItalianFiscalQuery request, TenantFiscalPreferences preferences, CancellationToken cancellationToken)
    {
        var byDefault = preferences.EnasarcoEnabled ? new FiscalPreviewEnasarco() : null;
        var option = request.Enasarco.HasValue ? request.Enasarco.Value : byDefault;

        if (option is null || option.Enabled == false)
        {
            return null;
        }

        var year = (request.Date ?? clock.UtcNow).Year;
        var limits = await enasarco.LimitsAsync(year, cancellationToken).ConfigureAwait(false);
        var (commissions, contributions) = await enasarco.YearToDateAsync(request.ContactId, year, cancellationToken).ConfigureAwait(false);
        return new ItalianFiscalEnasarco(
            option.Rate is { } rate ? Math.Round(rate, 2, MidpointRounding.AwayFromZero) : limits.Rate,
            limits.AnnualMaximumCommission,
            commissions,
            option.Reason?.ToUpperInvariant() ?? ItalianFiscalCatalog.DefaultEnasarcoReason,
            limits.AnnualMinimum,
            contributions);
    }
}
