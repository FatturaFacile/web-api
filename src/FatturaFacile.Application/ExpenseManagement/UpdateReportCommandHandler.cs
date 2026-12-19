// <copyright file="UpdateReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="UpdateReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="access">The report access.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateReportCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseReportAccess access,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(UpdateReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(UpdateReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var report = await access.RequireAsync(request.Id, viewer, cancellationToken).ConfigureAwait(false);
        ExpenseReportAccess.EnsureEditable(report);
        if (viewer.IsManager && request.EmployeeId is { } employee && employee != report.EmployeeId)
        {
            if (!(await actors.ListMemberIdsAsync(cancellationToken).ConfigureAwait(false)).Contains(employee))
            {
                throw ExpenseErrors.EmployeeNotFound();
            }

            report.EmployeeId = employee;
            report.UserId = employee;
        }

        var start = request.PeriodStart ?? report.PeriodStart;
        var end = request.PeriodEnd ?? report.PeriodEnd;
        if (end < start)
        {
            throw ExpenseErrors.PeriodReversed();
        }

        if (request.Title is not null)
        {
            report.Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim();
        }

        report.CostCenterId = request.CostCenterId ?? report.CostCenterId;
        report.PeriodStart = start;
        report.PeriodEnd = end;
        report.Currency = request.Currency is { } code ? code.ToUpperInvariant() : report.Currency;
        reports.Update(report);
        await audit.WriteAsync(report, new ExpenseAuditEntry("updated", viewer.UserId), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
