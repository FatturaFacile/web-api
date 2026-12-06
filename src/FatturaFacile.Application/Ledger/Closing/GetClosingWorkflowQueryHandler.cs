// <copyright file="GetClosingWorkflowQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// Handles <see cref="GetClosingWorkflowQuery"/>.
/// </summary>
/// <param name="workflow">The year-end closing workflow.</param>
public sealed class GetClosingWorkflowQueryHandler(YearEndClosingWorkflow workflow) : IRequestHandler<GetClosingWorkflowQuery, YearEndWorkflowStatusDto>
{
    /// <inheritdoc/>
    public Task<YearEndWorkflowStatusDto> Handle(GetClosingWorkflowQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return workflow.StatusAsync(request.Id, ClosingLedgerBooks.Resolve(request.Ledger), cancellationToken);
    }
}
