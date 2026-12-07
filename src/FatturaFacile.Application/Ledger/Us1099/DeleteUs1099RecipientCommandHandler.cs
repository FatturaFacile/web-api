// <copyright file="DeleteUs1099RecipientCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="DeleteUs1099RecipientCommand"/>: needs accounting access (Laravel policy "manageSettings"); the recipient is
/// soft-deleted and its payments with it (the Laravel foreign key cascades), so no orphan payment stays.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="recipients">The recipient repository.</param>
/// <param name="payments">The payment repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteUs1099RecipientCommandHandler(LedgerAccountingAccess access, IRepository<Us1099Recipient> recipients, IRepository<Us1099Payment> payments, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteUs1099RecipientCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteUs1099RecipientCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteUs1099RecipientCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var recipient = await recipients.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw Us1099Errors.RecipientMissing();
        foreach (var payment in await payments.ListAsync(p => p.RecipientId == recipient.Id, cancellationToken).ConfigureAwait(false))
        {
            payments.Remove(payment);
        }

        recipients.Remove(recipient);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
