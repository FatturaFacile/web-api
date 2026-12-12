// <copyright file="UpdateWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Handles <see cref="UpdateWaveRuleCommand"/> (Laravel "WaveRuleController::update").
/// </summary>
/// <param name="rules">The wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateWaveRuleCommandHandler(IRepository<WaveRule> rules, WaveRuleReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateWaveRuleCommand, WaveRuleDto>
{
    /// <inheritdoc/>
    public Task<WaveRuleDto> Handle(UpdateWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WaveRuleDto> HandleCoreAsync(UpdateWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.WaveRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveRuleNotFound();
        var sizing = new WaveRuleSizing(
            command.MinTasks.Value ?? rule.MinTasks,
            command.MaxTasks.Value ?? rule.MaxTasks,
            command.Priority.Value ?? rule.Priority);
        if (sizing.MinTasks > sizing.MaxTasks)
        {
            throw WmsErrors.WaveRuleBounds();
        }

        rule.Change(
            command.Name.Value ?? rule.Name,
            new WaveRuleCriteria(
                command.MinPriority.HasValue ? command.MinPriority.Value : rule.MinPriority,
                command.DueWithinHours.HasValue ? command.DueWithinHours.Value : rule.DueWithinHours,
                command.ReferencePrefix.HasValue ? command.ReferencePrefix.Value : rule.ReferencePrefix),
            sizing,
            command.IsActive.Value ?? rule.IsActive,
            command.Notes.HasValue ? command.Notes.Value : rule.Notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
