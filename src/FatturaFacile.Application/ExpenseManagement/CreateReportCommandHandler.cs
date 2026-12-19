// <copyright file="CreateReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="CreateReportCommand"/>.</summary>
/// <param name="reports">The expense reports.</param>
/// <param name="actors">The actors.</param>
/// <param name="tenantContext">The country and the currency of the company.</param>
/// <param name="numbering">The report numbers.</param>
/// <param name="audit">The history.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateReportCommandHandler(
    IRepository<ExpenseReport> reports,
    ExpenseActors actors,
    ExpenseTenantContext tenantContext,
    ExpenseReportNumbering numbering,
    ExpenseAudit audit,
    ExpenseReportPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateReportCommand, ExpenseClaimDto>
{
    /// <inheritdoc/>
    public Task<ExpenseClaimDto> Handle(CreateReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseClaimDto> HandleCoreAsync(CreateReportCommand request, CancellationToken cancellationToken)
    {
        var viewer = await actors.ViewerAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = viewer.IsManager ? request.EmployeeId : null;
        if (employeeId is { } employee && !(await actors.ListMemberIdsAsync(cancellationToken).ConfigureAwait(false)).Contains(employee))
        {
            throw ExpenseErrors.EmployeeNotFound();
        }

        var start = request.PeriodStart!.Value;
        var report = new ExpenseReport
        {
            ReportNumber = await numbering.NextAsync(start.Year, cancellationToken).ConfigureAwait(false),
            Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim(),
            EmployeeId = employeeId,
            UserId = employeeId ?? viewer.UserId,
            CostCenterId = request.CostCenterId,
            Jurisdiction = await tenantContext.JurisdictionAsync(cancellationToken).ConfigureAwait(false),
            PeriodStart = start,
            PeriodEnd = request.PeriodEnd!.Value,
            Currency = request.Currency is { } code ? code.ToUpperInvariant() : await tenantContext.BaseCurrencyAsync(cancellationToken).ConfigureAwait(false),
            Status = ExpenseReportStatuses.Draft,
        };
        await reports.AddAsync(report, cancellationToken).ConfigureAwait(false);
        await audit.WriteAsync(report, new ExpenseAuditEntry("created", viewer.UserId, ToStatus: report.Status), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(report, viewer, cancellationToken).ConfigureAwait(false);
    }
}
