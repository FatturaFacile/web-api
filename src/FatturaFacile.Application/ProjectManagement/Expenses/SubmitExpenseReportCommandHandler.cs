// <copyright file="SubmitExpenseReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="SubmitExpenseReportCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitExpenseReportCommandHandler(ExpenseReportBook book, ExpenseReportAccess access, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<SubmitExpenseReportCommand, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(SubmitExpenseReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(SubmitExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        access.EnsureCanChange(report);
        if ((await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false)).Count == 0)
        {
            throw ExpenseErrors.NoItems();
        }

        report.Status = PrjExpenseVocabulary.Submitted;
        report.SubmittedAt = clock.GetUtcNow().UtcDateTime;
        report.RejectedBy = null;
        report.RejectedAt = null;
        report.RejectionReason = null;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
