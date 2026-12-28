// <copyright file="UpdateGovSodRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="UpdateGovSodRuleCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateGovSodRuleCommandHandler(GovernanceAccess access, IRepository<GovSodRule> rules, GovernanceLedger ledger, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<UpdateGovSodRuleCommand, GovSodRuleDto>
{
    /// <inheritdoc/>
    public Task<GovSodRuleDto> Handle(UpdateGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodRuleDto> HandleCoreAsync(UpdateGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw GovernanceErrors.SodRuleNotFound();
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        rule.Title = input.Title ?? rule.Title;
        rule.Description = input.DescriptionSent ? input.Description : rule.Description;
        rule.DutiesA = input.DutiesA is { } a ? [.. a] : rule.DutiesA;
        rule.DutiesB = input.DutiesB is { } b ? [.. b] : rule.DutiesB;
        rule.Severity = input.Severity ?? rule.Severity;
        rule.IsActive = input.IsActive ?? rule.IsActive;
        rules.Update(rule);
        await ledger.RecordAsync("GOV_SOD_RULE_UPDATED", nameof(GovSodRule), rule.Id, new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = rule.Severity }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GovSodRuleDto>(rule);
    }
}
