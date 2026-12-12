// <copyright file="DeleteWaveRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Handles <see cref="DeleteWaveRuleCommand"/> (Laravel "WaveRuleController::destroy").
/// </summary>
/// <param name="rules">The wave rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteWaveRuleCommandHandler(IRepository<WaveRule> rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteWaveRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteWaveRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteWaveRuleCommand command, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(command.WaveRuleId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WaveRuleNotFound();
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
