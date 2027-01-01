// <copyright file="GetCrmAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Accounts;

/// <summary>Handles <see cref="GetCrmAccountQuery"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetCrmAccountQueryHandler(
    IRepository<CrmAccount> accounts,
    CrmAccountPresenter presenter)
    : IRequestHandler<GetCrmAccountQuery, CrmAccountDto>
{
    /// <inheritdoc/>
    public Task<CrmAccountDto> Handle(GetCrmAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmAccountDto> HandleCoreAsync(GetCrmAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmAccount), request.Id);
        return (await presenter.PresentAsync([account], cancellationToken).ConfigureAwait(false))[0];
    }
}
