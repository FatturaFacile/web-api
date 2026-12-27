// <copyright file="ConfigureGovSodDocumentRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>Handles <see cref="ConfigureGovSodDocumentRuleCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="documentRules">The rules.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfigureGovSodDocumentRuleCommandHandler(GovernanceAccess access, IRepository<GovSodDocumentRule> documentRules, GovernanceLedger ledger, IUnitOfWork unitOfWork) : IRequestHandler<ConfigureGovSodDocumentRuleCommand, GovSodDocumentRuleDto>
{
    /// <inheritdoc/>
    public Task<GovSodDocumentRuleDto> Handle(ConfigureGovSodDocumentRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GovSodDocumentRuleDto> HandleCoreAsync(ConfigureGovSodDocumentRuleCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureManagerAsync(cancellationToken).ConfigureAwait(false);
        var type = request.DocumentType;
        if (!GovSegregatedDocuments.All.Contains(type, StringComparer.Ordinal))
        {
            throw GovernanceErrors.SodUnknownDocument();
        }

        var found = await documentRules.ListAsync(r => r.DocumentType == type, cancellationToken).ConfigureAwait(false);
        var rule = found.Count > 0 ? found[0] : new GovSodDocumentRule { DocumentType = type };
        rule.Severity = request.Input.Severity!;
        rule.IsActive = request.Input.IsActive!.Value;
        if (found.Count > 0)
        {
            documentRules.Update(rule);
        }
        else
        {
            await documentRules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        await ledger.RecordAsync(
            "GOV_SOD_DOCUMENT_RULE_CONFIGURED",
            nameof(GovSodDocumentRule),
            rule.Id,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["document_type"] = type, ["severity"] = rule.Severity, ["is_active"] = rule.IsActive },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new GovSodDocumentRuleDto(type, rule.Severity, rule.IsActive, Configured: true);
    }
}
