// <copyright file="RunClosingStageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Handles <see cref="RunClosingStageCommand"/>.
/// </summary>
/// <param name="workflow">The year-end closing workflow.</param>
public sealed class RunClosingStageCommandHandler(YearEndClosingWorkflow workflow) : IRequestHandler<RunClosingStageCommand, YearEndStageRunDto>
{
    /// <inheritdoc/>
    public Task<YearEndStageRunDto> Handle(RunClosingStageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return workflow.ExecuteAsync(request.Id, ClosingLedgerBooks.Resolve(request.Ledger), request.Stage, cancellationToken);
    }
}
