// <copyright file="CguGuaranteeService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Engages and releases the comprehensive guarantee of a tracked authorization and appends the ledger entry. The caller saves,
/// so balance and ledger are written together; the authorization revision rejects concurrent changes.
/// </summary>
/// <param name="ledger">The guarantee ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class CguGuaranteeService(IRepository<CguLedgerEntry> ledger, IDateTimeProvider clock)
{
    /// <summary>Engages guarantee, refused when the ceiling would be exceeded.</summary>
    /// <param name="authorization">The tracked authorization.</param>
    /// <param name="referenceId">The lot.</param>
    /// <param name="duty">The suspended duty.</param>
    /// <param name="vat">The suspended VAT.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="BusinessRuleViolationException">The ceiling would be exceeded.</exception>
    public Task EngageAsync(CustomsWarehouseAuthorization authorization, Guid referenceId, decimal duty, decimal vat, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(authorization);
        var delta = duty + vat;
        var utilized = authorization.CguUtilizedAmount + delta;
        return utilized > authorization.CguMaxCeilingAmount
            ? throw BondedWarehouseErrors.CguCeilingExceeded(authorization.AvailablePlafond, delta, authorization.Currency)
            : AppendAsync(authorization, Entry(BondedWarehouseVocabulary.ReferenceMrnInbound, referenceId, BondedWarehouseVocabulary.Engage, duty, vat, delta), utilized, cancellationToken);
    }

    /// <summary>Releases guarantee after a discharge.</summary>
    /// <param name="authorization">The tracked authorization.</param>
    /// <param name="referenceId">The discharge movement.</param>
    /// <param name="duty">The duty of the discharged quantity.</param>
    /// <param name="vat">The VAT of the discharged quantity.</param>
    /// <param name="total">The guarantee released.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="BusinessRuleViolationException">More than the utilized guarantee would be released.</exception>
    public Task ReleaseAsync(CustomsWarehouseAuthorization authorization, Guid referenceId, decimal duty, decimal vat, decimal total, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(authorization);
        var utilized = authorization.CguUtilizedAmount - total;
        return utilized < 0m
            ? throw BondedWarehouseErrors.CguReleaseExceedsUtilized()
            : AppendAsync(authorization, Entry(BondedWarehouseVocabulary.ReferenceMrnDischarge, referenceId, BondedWarehouseVocabulary.Release, duty, vat, -total), utilized, cancellationToken);
    }

    private static CguLedgerEntry Entry(string referenceType, Guid referenceId, string direction, decimal duty, decimal vat, decimal signedDelta) => new()
    {
        ReferenceType = referenceType,
        ReferenceId = referenceId,
        MovementDirection = direction,
        DutyAmount = duty,
        VatAmount = vat,
        TotalCguDelta = signedDelta,
    };

    private Task AppendAsync(CustomsWarehouseAuthorization authorization, CguLedgerEntry entry, decimal utilized, CancellationToken cancellationToken)
    {
        authorization.CguUtilizedAmount = utilized;
        authorization.Revision++;
        entry.AuthorizationId = authorization.Id;
        entry.RunningUtilizedBalance = utilized;
        entry.RemainingPlafond = authorization.AvailablePlafond;
        entry.RecordedAt = clock.UtcNow;
        return ledger.AddAsync(entry, cancellationToken);
    }
}
