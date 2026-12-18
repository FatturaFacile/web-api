// <copyright file="MarkExpenseReportPaidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="MarkExpenseReportPaidCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class MarkExpenseReportPaidCommandHandler(ExpenseReportBook book, ExpenseReportAccess access, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<MarkExpenseReportPaidCommand, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(MarkExpenseReportPaidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(MarkExpenseReportPaidCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!await access.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            throw new ForbiddenAccessException();
        }

        if (!string.Equals(report.Status, PrjExpenseVocabulary.Approved, StringComparison.Ordinal))
        {
            throw ExpenseErrors.PaidOnlyApproved(report.Status);
        }

        report.Status = PrjExpenseVocabulary.Paid;
        report.PaidAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
