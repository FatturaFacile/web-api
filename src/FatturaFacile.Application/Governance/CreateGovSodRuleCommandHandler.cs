// <copyright file="CreateGovSodRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="CreateGovSodRuleCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="codes">The used codes.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateGovSodRuleCommandHandler(GovernanceAccess access, IRepository<GovSodRule> rules, IGovSodRuleCodes codes, GovernanceLedger ledger, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<CreateGovSodRuleCommand, GovSodRuleDto>
{
    /// <inheritdoc/>
    public Task<GovSodRuleDto> Handle(CreateGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodRuleDto> HandleCoreAsync(CreateGovSodRuleCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var used = await codes.ListAsync(cancellationToken).ConfigureAwait(false);
        if (used.Contains(input.Code, StringComparer.Ordinal))
        {
            throw GovernanceErrors.SodCodeTaken();
        }

        var rule = new GovSodRule
        {
            Code = input.Code!,
            Title = input.Title!,
            Description = input.Description,
            DutiesA = [.. input.DutiesA!],
            DutiesB = [.. input.DutiesB!],
            Severity = input.Severity ?? GovSodSeverities.Warn,
            IsActive = input.IsActive ?? true,
        };
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        await ledger.RecordAsync("GOV_SOD_RULE_CREATED", nameof(GovSodRule), rule.Id, new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = rule.Severity }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GovSodRuleDto>(rule);
    }
}
