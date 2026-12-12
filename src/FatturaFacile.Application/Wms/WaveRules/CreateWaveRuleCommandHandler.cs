// <copyright file="CreateWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Handles <see cref="CreateWaveRuleCommand"/> (Laravel "WaveRuleController::store").
/// </summary>
/// <param name="rules">The wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWaveRuleCommandHandler(IRepository<WaveRule> rules, WaveRuleReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWaveRuleCommand, WaveRuleDto>
{
    /// <inheritdoc/>
    public Task<WaveRuleDto> Handle(CreateWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WaveRuleDto> HandleCoreAsync(CreateWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var sizing = new WaveRuleSizing(
            command.MinTasks.Value ?? WaveRule.DefaultMinTasks,
            command.MaxTasks.Value ?? WaveRule.DefaultMaxTasks,
            command.Priority.Value ?? WaveRule.DefaultPriority);
        if (sizing.MinTasks > sizing.MaxTasks)
        {
            throw WmsErrors.WaveRuleBounds();
        }

        var rule = new WaveRule(
            command.WarehouseId.Value!.Value,
            command.Name.Value!,
            new WaveRuleCriteria(command.MinPriority.Value, command.DueWithinHours.Value, command.ReferencePrefix.Value),
            sizing,
            command.IsActive.Value ?? true,
            command.Notes.Value);
        rule.AssignTenant(tenants.TenantId);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
