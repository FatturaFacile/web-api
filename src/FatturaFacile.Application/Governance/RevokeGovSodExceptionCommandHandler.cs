// <copyright file="RevokeGovSodExceptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="RevokeGovSodExceptionCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="waivers">The exceptions.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The presenter.</param>
public sealed class RevokeGovSodExceptionCommandHandler(GovernanceAccess access, IRepository<GovSodWaiver> waivers, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork, GovernanceSodPresenter presenter) : IRequestHandler<RevokeGovSodExceptionCommand, GovSodExceptionDto>
{
    /// <inheritdoc/>
    public Task<GovSodExceptionDto> Handle(RevokeGovSodExceptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodExceptionDto> HandleCoreAsync(RevokeGovSodExceptionCommand request, CancellationToken cancellationToken)
    {
        var waiver = await waivers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GovernanceErrors.SodExceptionNotFound();
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        if (waiver.RevokedAt is not null)
        {
            throw GovernanceErrors.SodExceptionRevoked();
        }

        waiver.RevokedAt = clock.UtcNow;
        waivers.Update(waiver);
        await ledger.RecordAsync(
            "GOV_SOD_EXCEPTION_REVOKED",
            nameof(GovSodWaiver),
            waiver.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["rule_id"] = waiver.RuleId, ["user_id"] = waiver.UserId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([waiver], cancellationToken).ConfigureAwait(false))[0];
    }
}
