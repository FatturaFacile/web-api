// <copyright file="UpdateSlottingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Handles <see cref="UpdateSlottingRuleCommand"/> (Laravel "SlottingRuleController::update").
/// </summary>
/// <param name="rules">The slotting rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSlottingRuleCommandHandler(IRepository<SlottingRule> rules, SlottingRuleReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateSlottingRuleCommand, SlottingRuleDto>
{
    /// <inheritdoc/>
    public Task<SlottingRuleDto> Handle(UpdateSlottingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingRuleDto> HandleCoreAsync(UpdateSlottingRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.SlottingRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.SlottingRuleNotFound();
        var selection = new SlottingRuleSelection(
            command.AbcClass.HasValue ? command.AbcClass.Value : rule.AbcClass,
            command.MinVelocity.HasValue ? command.MinVelocity.Value : rule.MinVelocity,
            command.MaxVelocity.HasValue ? command.MaxVelocity.Value : rule.MaxVelocity);
        if (selection.MinVelocity > selection.MaxVelocity)
        {
            throw WmsErrors.SlottingRuleBounds();
        }

        rule.Change(
            command.Name.Value ?? rule.Name,
            selection,
            new SlottingRuleTarget(
                command.TargetBinType.Value ?? rule.TargetBinType,
                command.TargetZoneId.HasValue ? command.TargetZoneId.Value : rule.TargetZoneId,
                command.Priority.Value ?? rule.Priority),
            command.IsActive.Value ?? rule.IsActive,
            command.Notes.HasValue ? command.Notes.Value : rule.Notes);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
