// <copyright file="DeleteCrmAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="DeleteCrmAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmAccountCommandHandler(
    IRepository<CrmAccount> accounts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmAccountCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), request.Id);
        accounts.Remove(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
