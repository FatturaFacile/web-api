// <copyright file="DeletePickingWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Handles <see cref="DeletePickingWaveRuleCommand"/> (Laravel "PickingWaveRuleController::destroy").
/// </summary>
/// <param name="rules">The picking wave rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePickingWaveRuleCommandHandler(IRepository<PickingWaveRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePickingWaveRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeletePickingWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePickingWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.RuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingWaveRuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
