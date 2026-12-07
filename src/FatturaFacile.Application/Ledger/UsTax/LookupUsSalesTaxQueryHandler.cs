// <copyright file="LookupUsSalesTaxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Handles <see cref="LookupUsSalesTaxQuery"/>: needs accounting access (Laravel policy "viewRegisters"); a ZIP code that belongs to
/// no state is refused when the state is missing.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="resolver">The rate resolver.</param>
/// <param name="nexuses">The nexus repository.</param>
/// <param name="clock">The clock, for the default day.</param>
public sealed class LookupUsSalesTaxQueryHandler(LedgerAccountingAccess access, UsSalesTaxRateResolver resolver, IRepository<UsTaxNexus> nexuses, IDateTimeProvider clock)
    : IRequestHandler<LookupUsSalesTaxQuery, UsTaxLookupDto>
{
    /// <inheritdoc/>
    public Task<UsTaxLookupDto> Handle(LookupUsSalesTaxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsTaxLookupDto> HandleCoreAsync(LookupUsSalesTaxQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var state = string.IsNullOrWhiteSpace(request.State)
            ? UsSalesTaxRateCatalog.StateOfZip(request.Zip) ?? throw UsTaxErrors.Refuse("zip", "The zip field does not belong to a US state.")
            : request.State.ToUpperInvariant();
        var day = request.Date ?? DateOnly.FromDateTime(clock.UtcNow);
        var applicable = await resolver.ResolveAsync(state, day, request.County, request.City, request.Zip, cancellationToken).ConfigureAwait(false);
        var nexus = await nexuses.AnyAsync(n => n.State == state && n.EstablishedOn <= day && (n.EndedOn == null || n.EndedOn >= day), cancellationToken).ConfigureAwait(false);
        return new UsTaxLookupDto(
            state,
            request.Zip,
            LedgerDateFormat.Day(day),
            VatSettlementDto.Four(applicable.Sum(a => a.Rate.RatePercent)),
            nexus,
            [.. applicable.Select(a => new UsTaxLookupRateDto(a.Jurisdiction.Id, a.Jurisdiction.Code, a.Jurisdiction.Name, a.Jurisdiction.Level, VatSettlementDto.Four(a.Rate.RatePercent), a.Rate.AppliesToShipping))]);
    }
}
