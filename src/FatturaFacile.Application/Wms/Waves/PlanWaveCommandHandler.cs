// <copyright file="PlanWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Handles <see cref="PlanWaveCommand"/> (Laravel "WaveService::plan"): the rule must be active and select at least its minimum of
/// tasks, which then join the new wave.
/// </summary>
/// <param name="waves">The waves.</param>
/// <param name="rules">The wave rules.</param>
/// <param name="tasks">The WMS tasks.</param>
/// <param name="selector">The task selection.</param>
/// <param name="numbering">The wave numbering.</param>
/// <param name="reader">The wave presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PlanWaveCommandHandler(
    IRepository<WmsWave> waves,
    IRepository<WaveRule> rules,
    IRepository<WmsTask> tasks,
    WaveTaskSelector selector,
    WaveNumbering numbering,
    WaveReader reader,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PlanWaveCommand, WaveDto>
{
    /// <inheritdoc/>
    public Task<WaveDto> Handle(PlanWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WaveDto> HandleCoreAsync(PlanWaveCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.WaveRuleId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveRuleNotFound();
        if (!rule.IsActive)
        {
            throw WmsErrors.WaveRuleInactive();
        }

        var selected = await selector.SelectAsync(rule, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        if (selected.Count < rule.MinTasks)
        {
            throw WmsErrors.WaveNotEnoughTasks(selected.Count, rule.MinTasks);
        }

        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var wave = new WmsWave(rule.WarehouseId, rule.Id, number, selected.Count);
        wave.AssignTenant(tenants.TenantId);
        await waves.AddAsync(wave, cancellationToken).ConfigureAwait(false);
        foreach (var task in selected)
        {
            task.JoinWave(wave.Id);
            tasks.Update(task);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([wave], cancellationToken).ConfigureAwait(false))[0];
    }
}
