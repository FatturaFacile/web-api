// <copyright file="TaxVstStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Finds and presents the declarations and refund claims of the company.</summary>
/// <param name="declarations">The declarations.</param>
/// <param name="claims">The claims.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class TaxVstStore(
    IRepository<TaxVstDeclaration> declarations,
    IRepository<TaxVstRefundClaim> claims,
    IMapper mapper,
    TimeProvider time)
{
    /// <summary>Gets today.</summary>
    public DateOnly Today => DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);

    /// <summary>Gets the current instant.</summary>
    public DateTime Now => time.GetUtcNow().UtcDateTime;

    /// <summary>Gets a tracked declaration of the company.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked declaration.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The declaration does not exist.</exception>
    public async Task<TaxVstDeclaration> RequireDeclarationAsync(Guid id, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return declaration is { IsDeleted: false } ? declaration : throw TaxVstErrors.DeclarationNotFound();
    }

    /// <summary>Gets a tracked refund claim of the company.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked claim.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The claim does not exist.</exception>
    public async Task<TaxVstRefundClaim> RequireClaimAsync(Guid id, CancellationToken cancellationToken)
    {
        var claim = await claims.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return claim is { IsDeleted: false } ? claim : throw TaxVstErrors.ClaimNotFound();
    }

    /// <summary>Presents a declaration with the state of its deadline.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The DTO.</returns>
    public TaxVstDeclarationDto Present(TaxVstDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        var open = !string.Equals(declaration.Status, TaxVstStatuses.Paid, StringComparison.Ordinal);
        var days = TaxVstCalculator.DaysRemaining(declaration.PaymentDeadline, Today);
        return mapper.Map<TaxVstDeclarationDto>(declaration) with
        {
            DaysRemaining = open ? days : null,
            Overdue = open && days < 0,
            PaidLate = declaration.PaidOn > declaration.PaymentDeadline,
        };
    }

    /// <summary>Presents a refund claim with the state of its expiry.</summary>
    /// <param name="claim">The claim.</param>
    /// <returns>The DTO.</returns>
    public TaxVstRefundClaimDto Present(TaxVstRefundClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);
        var open = !string.Equals(claim.Status, TaxVstStatuses.Refunded, StringComparison.Ordinal);
        var days = TaxVstCalculator.DaysRemaining(claim.ClaimDeadline, Today);
        return mapper.Map<TaxVstRefundClaimDto>(claim) with
        {
            DaysRemaining = open ? days : null,
            Expired = string.Equals(claim.Status, TaxVstStatuses.Draft, StringComparison.Ordinal) && days < 0,
        };
    }
}
