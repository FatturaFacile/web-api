// <copyright file="DeleteSlottingRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Handles <see cref="DeleteSlottingRuleCommand"/> (Laravel "SlottingRuleController::destroy").
/// </summary>
/// <param name="rules">The slotting rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSlottingRuleCommandHandler(IRepository<SlottingRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSlottingRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteSlottingRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteSlottingRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.SlottingRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.SlottingRuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
