// <copyright file="DeleteGovSodRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="DeleteGovSodRuleCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGovSodRuleCommandHandler(GovernanceAccess access, IRepository<GovSodRule> rules, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<DeleteGovSodRuleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GovernanceErrors.SodRuleNotFound();
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        rules.Remove(rule);
        await ledger.RecordAsync("GOV_SOD_RULE_DELETED", nameof(GovSodRule), rule.Id, details: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
