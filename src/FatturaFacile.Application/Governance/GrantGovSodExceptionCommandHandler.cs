// <copyright file="GrantGovSodExceptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="GrantGovSodExceptionCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="waivers">The exceptions.</param>
/// <param name="directory">The members.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GrantGovSodExceptionCommandHandler(GovernanceAccess access, IRepository<GovSodRule> rules, IRepository<GovSodWaiver> waivers, GovernanceDirectory directory, GovernanceLedger ledger, GovernanceClock clock, IUnitOfWork unitOfWork, GovernanceSodPresenter presenter) : IRequestHandler<GrantGovSodExceptionCommand, GovSodExceptionDto>
{
    /// <inheritdoc/>
    public Task<GovSodExceptionDto> Handle(GrantGovSodExceptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodExceptionDto> HandleCoreAsync(GrantGovSodExceptionCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureApproverAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var approver = access.UserId ?? throw GovernanceErrors.Forbidden();
        var userId = input.UserId!.Value;
        var ruleId = input.RuleId!.Value;
        if (userId == approver)
        {
            throw GovernanceErrors.SodSelfApproval();
        }

        var expires = input.ExpiresAt!.Value;
        if (expires <= clock.Today || expires > clock.Today.AddYears(1))
        {
            throw GovernanceErrors.SodExpiryOutOfRange();
        }

        if (!await rules.AnyAsync(r => r.Id == ruleId, cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.SodUnknownRule();
        }

        await directory.EnsureMemberAsync(userId, "user_id", cancellationToken).ConfigureAwait(false);
        var waiver = new GovSodWaiver { RuleId = ruleId, UserId = userId, Justification = input.Justification!, ApprovedBy = approver, ExpiresAt = expires };
        await waivers.AddAsync(waiver, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync(
            "GOV_SOD_EXCEPTION_GRANTED",
            nameof(GovSodWaiver),
            waiver.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["rule_id"] = ruleId, ["user_id"] = userId, ["expires_at"] = expires },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentAsync([waiver], cancellationToken).ConfigureAwait(false))[0];
    }
}
