// <copyright file="DeleteHealthExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>
/// Handles <see cref="DeleteHealthExpenseCommand"/>. The row is soft deleted, so the fiscal code of the patient is erased first.
/// </summary>
/// <param name="expenses">The expenses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteHealthExpenseCommandHandler(IRepository<HealthExpense> expenses, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteHealthExpenseCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteHealthExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteHealthExpenseCommand request, CancellationToken cancellationToken)
    {
        var expense = await expenses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HealthExpenseErrors.ExpenseNotFound();
        expense.PatientFiscalCodeProtected = null;
        expenses.Remove(expense);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
