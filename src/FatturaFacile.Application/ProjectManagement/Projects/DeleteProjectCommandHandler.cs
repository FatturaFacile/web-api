// <copyright file="DeleteProjectCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Billing;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Handles <see cref="DeleteProjectCommand"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="book">The book.</param>
/// <param name="projects">The projects.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="time">The logged hours.</param>
/// <param name="timers">The running timers.</param>
/// <param name="expenses">The expense report lines.</param>
/// <param name="contracts">The billing contracts.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class DeleteProjectCommandHandler(PrjAccess access, ProjectBook book, IRepository<PrjProject> projects, IRepository<PrjCostEntry> costs, IRepository<PrjTimeEntry> time, IRepository<PrjActiveTimer> timers, IRepository<PrjExpenseItem> expenses, IRepository<PrjBillingContract> contracts, IUnitOfWork unitOfWork) : IRequestHandler<DeleteProjectCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(project.Status, PrjVocabulary.Draft, StringComparison.Ordinal))
        {
            throw new ForbiddenAccessException();
        }

        if (await time.AnyAsync(t => t.ProjectId == project.Id && t.HoursWorked > 0m, cancellationToken).ConfigureAwait(false))
        {
            throw TimesheetErrors.ProjectHasTime();
        }

        if (await expenses.AnyAsync(e => e.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.ProjectHasExpenses();
        }

        if (await contracts.AnyAsync(c => c.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw BillingErrors.ProjectHasBilling();
        }

        if (await costs.AnyAsync(c => c.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.ProjectHasCosts();
        }

        foreach (var timer in await timers.ListAsync(t => t.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            timers.Remove(timer);
        }

        projects.Remove(project);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
