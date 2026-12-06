// <copyright file="RunFxRevaluationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Handles <see cref="RunFxRevaluationCommand"/>.
/// </summary>
/// <param name="service">The revaluation service.</param>
public sealed class RunFxRevaluationCommandHandler(OpenItemFxRevaluationService service) : IRequestHandler<RunFxRevaluationCommand, IReadOnlyList<FxRevaluationDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<FxRevaluationDto>> Handle(RunFxRevaluationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<FxRevaluationDto>> HandleCoreAsync(RunFxRevaluationCommand command, CancellationToken cancellationToken)
    {
        var rows = await service.RevalueAsync(command.RevaluationDate!.Value, command.Currency, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(FxRevaluationDto.From)];
    }
}
