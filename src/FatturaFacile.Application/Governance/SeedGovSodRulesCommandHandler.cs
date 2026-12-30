// <copyright file="SeedGovSodRulesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="SeedGovSodRulesCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="rules">The rules.</param>
/// <param name="codes">The used codes.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SeedGovSodRulesCommandHandler(GovernanceAccess access, IRepository<GovSodRule> rules, IGovSodRuleCodes codes, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<SeedGovSodRulesCommand, GovSodSeedResultDto>
{
    /// <inheritdoc/>
    public Task<GovSodSeedResultDto> Handle(SeedGovSodRulesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<GovSodSeedResultDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var used = (await codes.ListAsync(cancellationToken).ConfigureAwait(false)).ToHashSet(StringComparer.Ordinal);
        var created = 0;
        foreach (var definition in SodRuleCatalog.All.Where(d => !used.Contains(d.Code)))
        {
            var rule = new GovSodRule
            {
                Code = definition.Code,
                Title = definition.Title,
                Description = definition.Description,
                DutiesA = [.. definition.DutiesA],
                DutiesB = [.. definition.DutiesB],
                Severity = definition.Severity,
            };
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
            await ledger.RecordAsync("GOV_SOD_RULE_CREATED", nameof(GovSodRule), rule.Id, new Dictionary<string, object?>(StringComparer.Ordinal) { ["severity"] = rule.Severity }, cancellationToken).ConfigureAwait(false);
            created++;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GovSodSeedResultDto(created, SodRuleCatalog.All.Count - created);
    }
}
