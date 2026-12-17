// <copyright file="RecordExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="RecordExpenseCommand"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="costing">The costing.</param>
/// <param name="reader">The reader.</param>
public sealed class RecordExpenseCommandHandler(
    ProjectBook projects,
    ProjectCosting costing,
    CostEntryReader reader) : IRequestHandler<RecordExpenseCommand, CostEntryDto>
{
    /// <inheritdoc/>
    public Task<CostEntryDto> Handle(RecordExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostEntryDto> HandleCoreAsync(RecordExpenseCommand request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        if (PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal))
        {
            throw new ForbiddenAccessException();
        }

        var type = request.ExpenseCategory.Value!;
        var amount = CostFigures.Amount(request.Amount.Value!.Value);
        var booking = new CostBooking
        {
            Category = type switch
            {
                "subcontractor" => "supplier",
                "equipment" => "equipment",
                _ => "expense",
            },
            SourceType = PrjCostVocabulary.ExpenseSource,
            SourceId = request.ReceiptDocumentId.Value ?? Guid.CreateVersion7(),
            Description = $"[{type}] {request.Description.Value}",
            Quantity = 1m,
            UnitCost = amount,
            TotalCost = amount,
            IncurredDate = request.IncurredDate.Value!.Value,
            PhaseId = request.PhaseId.Value,
            TaskId = request.TaskId.Value,
            IsBillable = request.IsBillable.Value ?? true,
            ApprovalStatus = PrjCostVocabulary.Pending,
        };
        var entry = await costing.RecordAsync(project, booking, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(entry, cancellationToken).ConfigureAwait(false);
    }
}
