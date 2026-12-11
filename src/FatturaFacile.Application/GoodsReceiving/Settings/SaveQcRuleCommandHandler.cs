// <copyright file="SaveQcRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GoodsReceiving.Settings;

/// <summary>
/// Handles <see cref="SaveQcRuleCommand"/> (Laravel "GoodsReceivingSettingsService::saveQcRule"): a buyer saves the protocol of a
/// scope; the scope must name a record of the company.
/// </summary>
/// <param name="rules">The quality-control protocols.</param>
/// <param name="scopes">The scope directory.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveQcRuleCommandHandler(
    IRepository<GoodsReceivingQcRule> rules,
    ScopeDirectory scopes,
    GoodsReceivingAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveQcRuleCommand, QcRuleDto>
{
    /// <summary>
    /// Builds the view of a rule.
    /// </summary>
    /// <param name="rule">The rule.</param>
    /// <param name="labels">The display labels by "type:id".</param>
    /// <returns>The view.</returns>
    public static QcRuleDto Present(GoodsReceivingQcRule rule, IReadOnlyDictionary<string, string> labels)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(labels);
        _ = labels.TryGetValue(ScopeDirectory.Key(rule.ScopeType, rule.ScopeId), out var label);
        return new QcRuleDto(rule.Id, rule.ScopeType, rule.ScopeId, label, rule.IsRequired, rule.Notes);
    }

    /// <inheritdoc/>
    public Task<QcRuleDto> Handle(SaveQcRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QcRuleDto> HandleCoreAsync(SaveQcRuleCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureBuyerAsync(cancellationToken).ConfigureAwait(false);
        var scope = command.ScopeType.Value!;
        var scopeId = command.ScopeId.Value!.Value;
        if (!await scopes.ExistsAsync(scope, scopeId, cancellationToken).ConfigureAwait(false))
        {
            throw GoodsReceivingErrors.InvalidScope(scope);
        }

        var existing = (await rules.ListAsync(r => r.ScopeType == scope && r.ScopeId == scopeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var rule = existing is null ? null : await rules.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (rule is null)
        {
            rule = new GoodsReceivingQcRule(scope, scopeId);
            rule.AssignTenant(tenants.TenantId);
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rules.Update(rule);
        }

        rule.Set(command.IsRequired.Value!.Value, command.Notes.Value);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var labels = await scopes.LabelsAsync([(rule.ScopeType, (Guid?)rule.ScopeId)], cancellationToken).ConfigureAwait(false);
        return Present(rule, labels);
    }
}
