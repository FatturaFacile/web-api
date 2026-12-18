// <copyright file="GetExpenseReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>Handles <see cref="GetExpenseReportQuery"/>.</summary>
/// <param name="book">The reports.</param>
/// <param name="access">The rights.</param>
public sealed class GetExpenseReportQueryHandler(ExpenseReportBook book, ExpenseReportAccess access) : IRequestHandler<GetExpenseReportQuery, ExpenseReportDto>
{
    /// <inheritdoc/>
    public Task<ExpenseReportDto> Handle(GetExpenseReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ExpenseReportDto> HandleCoreAsync(GetExpenseReportQuery request, CancellationToken cancellationToken)
    {
        var report = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanViewAsync(report, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
