// <copyright file="CreatePickingWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="CreatePickingWaveRuleCommand"/> (Laravel "PickingWaveRuleController::store").
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="tenants">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePickingWaveRuleCommandHandler(IRepository<PickingWaveRule> rules, PickingWaveRuleReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePickingWaveRuleCommand, PickingWaveRuleDto>
{
    /// <inheritdoc/>
    public Task<PickingWaveRuleDto> Handle(CreatePickingWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveRuleDto> HandleCoreAsync(CreatePickingWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = new PickingWaveRule(command.WarehouseId.Value!.Value, PickingWaveRuleTermsBuilder.ForNew(command));
        rule.AssignTenant(tenants.TenantId);
        await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
