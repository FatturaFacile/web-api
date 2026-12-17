// <copyright file="GetBudgetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Projects;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="GetBudgetQuery"/>.</summary>
/// <param name="projects">The projects.</param>
/// <param name="book">The book.</param>
public sealed class GetBudgetQueryHandler(
    ProjectBook projects,
    BudgetBook book) : IRequestHandler<GetBudgetQuery, BudgetDto>
{
    /// <inheritdoc/>
    public Task<BudgetDto> Handle(GetBudgetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetDto> HandleCoreAsync(GetBudgetQuery request, CancellationToken cancellationToken)
    {

        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var budget = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.BudgetNotFound();
        return await book.DescribeAsync(budget, includeReport: true, cancellationToken).ConfigureAwait(false);
    }
}
