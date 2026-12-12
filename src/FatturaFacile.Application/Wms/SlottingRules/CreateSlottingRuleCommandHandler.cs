// <copyright file="CreateSlottingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Handles <see cref="CreateSlottingRuleCommand"/> (Laravel "SlottingRuleController::store").
/// </summary>
/// <param name="rules">The slotting rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSlottingRuleCommandHandler(IRepository<SlottingRule> rules, SlottingRuleReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSlottingRuleCommand, SlottingRuleDto>
{
    /// <inheritdoc/>
    public Task<SlottingRuleDto> Handle(CreateSlottingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlottingRuleDto> HandleCoreAsync(CreateSlottingRuleCommand command, CancellationToken cancellationToken)
    {
        var selection = new SlottingRuleSelection(command.AbcClass.Value, command.MinVelocity.Value, command.MaxVelocity.Value);
        if (selection.MinVelocity > selection.MaxVelocity)
        {
            throw WmsErrors.SlottingRuleBounds();
        }

        var rule = new SlottingRule(
            command.WarehouseId.Value!.Value,
            command.Name.Value!,
            selection,
            new SlottingRuleTarget(command.TargetBinType.Value!, command.TargetZoneId.Value, command.Priority.Value ?? SlottingRule.DefaultPriority),
            command.IsActive.Value ?? true,
            command.Notes.Value);
        rule.AssignTenant(tenants.TenantId);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
