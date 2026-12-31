// <copyright file="RecordFivePerMilleExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Handles <see cref="RecordFivePerMilleExpenseCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="expenses">The expenses.</param>
/// <param name="categories">The categories.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordFivePerMilleExpenseCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFivePerMilleAllocation> allocations,
    IRepository<AssociationFivePerMilleExpense> expenses,
    IRepository<AssociationExpenseCategory> categories,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordFivePerMilleExpenseCommand, FivePerMilleExpenseDto>
{
    /// <inheritdoc/>
    public Task<FivePerMilleExpenseDto> Handle(RecordFivePerMilleExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FivePerMilleExpenseDto> HandleCoreAsync(RecordFivePerMilleExpenseCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var allocation = await allocations.GetByIdAsync(request.AllocationId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Allocation not found.");
        var categoryId = request.CategoryId!.Value;
        if (!await categories.AnyAsync(c => c.Id == categoryId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("category_id", "The selected category_id does not exist.");
        }

        var spent = (await expenses.ListAsync(e => e.AllocationId == allocation.Id, cancellationToken).ConfigureAwait(false)).Sum(e => e.Amount);
        if (spent + request.Amount!.Value > allocation.Amount)
        {
            throw AssociationErrors.RuleViolation("association_finance.five_per_mille_exceeded", "The expenses exceed the amount received.");
        }

        var expense = new AssociationFivePerMilleExpense
        {
            AllocationId = allocation.Id,
            CategoryId = categoryId,
            IncurredOn = request.IncurredOn!.Value,
            Description = request.Description!,
            Amount = request.Amount.Value,
        };
        await expenses.AddAsync(expense, cancellationToken).ConfigureAwait(false);

        // Raises the version of the allocation, so two concurrent expenses cannot both fit the same remainder.
        allocations.Update(allocation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new FivePerMilleExpenseDto(expense.Id, expense.AllocationId, expense.CategoryId, expense.IncurredOn, expense.Description, expense.Amount);
    }
}
