// <copyright file="DeleteUs1099PaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="DeleteUs1099PaymentCommand"/>: needs accounting access (Laravel policy "manageSettings"); the payment is
/// soft-deleted, so its supplier payment can be reported again.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="payments">The payment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUs1099PaymentCommandHandler(LedgerAccountingAccess access, IRepository<Us1099Payment> payments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUs1099PaymentCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUs1099PaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUs1099PaymentCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var payment = await payments.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw Us1099Errors.PaymentMissing();
        payments.Remove(payment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
