// <copyright file="DeleteAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="DeleteAccountCommand"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteAccountCommandHandler(
    IRepository<CertifiedMailAccount> accounts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAccountCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound();
        accounts.Remove(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
