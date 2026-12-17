// <copyright file="DecideExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="DecideExpenseCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="costing">The costing.</param>
/// <param name="reader">The reader.</param>
/// <param name="entries">The entries.</param>
public sealed class DecideExpenseCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    ProjectCosting costing,
    CostEntryReader reader,
    IRepository<PrjCostEntry> entries) : IRequestHandler<DecideExpenseCommand, CostEntryDto>
{
    /// <inheritdoc/>
    public Task<CostEntryDto> Handle(DecideExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CostEntryDto> HandleCoreAsync(DecideExpenseCommand request, CancellationToken cancellationToken)
    {

        var entry = await entries.GetByIdAsync(request.ExpenseId, cancellationToken).ConfigureAwait(false);
        if (entry is null || !string.Equals(entry.CostSourceType, PrjCostVocabulary.ExpenseSource, StringComparison.Ordinal))
        {
            throw CostingErrors.ExpenseNotFound();
        }

        var project = await projects.RequireAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        await costing.DecideAsync(project, entry, request.Approve ? null : request.Reason.Value, cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(entry, cancellationToken).ConfigureAwait(false);
    }
}
