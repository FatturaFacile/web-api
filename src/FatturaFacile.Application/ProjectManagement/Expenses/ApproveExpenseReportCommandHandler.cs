// <copyright file="ApproveExpenseReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="ApproveExpenseReportCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="booking">The costs.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ApproveExpenseReportCommandHandler(ExpenseReportBook book, ExpenseReportAccess access, ExpenseBooking booking, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<ApproveExpenseReportCommand, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(ApproveExpenseReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(ApproveExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanDecideAsync(report, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(report.Status, PrjExpenseVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw ExpenseErrors.ApproveOnlySubmitted(report.Status);
        }

        var lines = await book.ItemsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        await booking.BookAsync(report, lines, cancellationToken).ConfigureAwait(false);
        report.Status = PrjExpenseVocabulary.Approved;
        report.ApprovedBy = access.Me();
        report.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
