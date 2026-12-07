// <copyright file="UsSalesTaxCalculationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Calculates the sales tax of a sale (Laravel "UsSalesTaxService" calculate): every jurisdiction that covers the place charges its
/// rate in force on the day on the goods, and on the shipping charge when its rate applies to it; an active exemption certificate
/// of the customer removes the tax of the jurisdictions it covers. Each jurisdiction rounds its tax to cents.
/// </summary>
/// <param name="resolver">The rate resolver.</param>
/// <param name="certificates">The exemption certificate repository.</param>
/// <param name="nexuses">The nexus repository.</param>
public sealed class UsSalesTaxCalculationService(UsSalesTaxRateResolver resolver, IRepository<UsTaxExemptionCertificate> certificates, IRepository<UsTaxNexus> nexuses)
{
    /// <summary>
    /// Calculates the tax of a sale.
    /// </summary>
    /// <param name="sale">The sale: state, amounts, place and customer.</param>
    /// <param name="day">The day of the sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculation.</returns>
    public Task<UsTaxCalculationDto> CalculateAsync(CalculateUsSalesTaxQuery sale, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sale);
        return CalculateCoreAsync(sale, day, cancellationToken);
    }

    private static decimal Cents(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private async Task<UsTaxCalculationDto> CalculateCoreAsync(CalculateUsSalesTaxQuery sale, DateOnly day, CancellationToken cancellationToken)
    {
        var state = sale.State!.ToUpperInvariant();
        var taxableAmount = sale.TaxableAmount.GetValueOrDefault();
        var shippingAmount = sale.ShippingAmount.GetValueOrDefault();
        var applicable = await resolver.ResolveAsync(state, day, sale.County, sale.City, sale.Zip, cancellationToken).ConfigureAwait(false);
        var held = new List<UsTaxExemptionCertificate>();
        if (sale.CustomerId is { } contact)
        {
            held.AddRange(await certificates.ListAsync(c => c.ContactId == contact && c.State == state, cancellationToken).ConfigureAwait(false));
        }

        var nexus = await nexuses.AnyAsync(n => n.State == state && n.EstablishedOn <= day && (n.EndedOn == null || n.EndedOn >= day), cancellationToken).ConfigureAwait(false);

        var lines = new List<UsTaxCalculationLineDto>();
        var charged = 0m;
        var tax = 0m;
        foreach (var (jurisdiction, rate) in applicable)
        {
            var certificate = held.FirstOrDefault(c => c.Exempts(day, jurisdiction.Id));
            var onGoods = certificate is null ? Cents(taxableAmount * rate.RatePercent / 100m) : 0m;
            var onShipping = certificate is null && rate.AppliesToShipping ? Cents(shippingAmount * rate.RatePercent / 100m) : 0m;
            charged += certificate is null ? rate.RatePercent : 0m;
            tax += onGoods + onShipping;
            lines.Add(new UsTaxCalculationLineDto(
                jurisdiction.Id,
                jurisdiction.Code,
                jurisdiction.Name,
                jurisdiction.Level,
                VatSettlementDto.Four(rate.RatePercent),
                rate.AppliesToShipping,
                certificate is not null,
                certificate?.Id,
                VatSettlementDto.Two(onGoods),
                VatSettlementDto.Two(onShipping),
                VatSettlementDto.Two(onGoods + onShipping)));
        }

        return new UsTaxCalculationDto(
            state,
            LedgerDateFormat.Day(day),
            VatSettlementDto.Two(taxableAmount),
            VatSettlementDto.Two(shippingAmount),
            VatSettlementDto.Four(charged),
            VatSettlementDto.Two(tax),
            VatSettlementDto.Two(taxableAmount + shippingAmount + tax),
            lines.Count > 0 && lines.TrueForAll(l => l.Exempt),
            nexus,
            lines);
    }
}
