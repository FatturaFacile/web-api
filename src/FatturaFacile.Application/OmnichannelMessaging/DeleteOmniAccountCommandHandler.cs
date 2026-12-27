// <copyright file="DeleteOmniAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="DeleteOmniAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="rules">The account rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteOmniAccountCommandHandler(IRepository<OmniMessagingAccount> accounts, OmniAccounts rules, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteOmniAccountCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteOmniAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteOmniAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        accounts.Remove(account);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
