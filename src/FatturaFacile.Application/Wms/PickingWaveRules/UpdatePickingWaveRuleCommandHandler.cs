// <copyright file="UpdatePickingWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="UpdatePickingWaveRuleCommand"/> (Laravel "PickingWaveRuleController::update").
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="reader">The rule presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePickingWaveRuleCommandHandler(IRepository<PickingWaveRule> rules, PickingWaveRuleReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePickingWaveRuleCommand, PickingWaveRuleDto>
{
    /// <inheritdoc/>
    public Task<PickingWaveRuleDto> Handle(UpdatePickingWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingWaveRuleDto> HandleCoreAsync(UpdatePickingWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingWaveRuleNotFound();
        rule.Change(PickingWaveRuleTermsBuilder.ForChange(command, rule));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([rule], cancellationToken).ConfigureAwait(false))[0];
    }
}
