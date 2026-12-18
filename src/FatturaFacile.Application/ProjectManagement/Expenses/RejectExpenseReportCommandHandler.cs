// <copyright file="RejectExpenseReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="RejectExpenseReportCommand"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RejectExpenseReportCommandHandler(ExpenseReportBook book, ExpenseReportAccess access, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<RejectExpenseReportCommand, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(RejectExpenseReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(RejectExpenseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanDecideAsync(report, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(report.Status, PrjExpenseVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw ExpenseErrors.RejectOnlySubmitted(report.Status);
        }

        report.Status = PrjExpenseVocabulary.Rejected;
        report.RejectedBy = access.Me();
        report.RejectedAt = clock.GetUtcNow().UtcDateTime;
        report.RejectionReason = request.Reason.Value;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
