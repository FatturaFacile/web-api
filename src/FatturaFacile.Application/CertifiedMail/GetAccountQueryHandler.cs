// <copyright file="GetAccountQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="GetAccountQuery"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetAccountQueryHandler(
    IRepository<CertifiedMailAccount> accounts,
    IMapper mapper)
    : IRequestHandler<GetAccountQuery, AccountDto>
{
    /// <inheritdoc/>
    public Task<AccountDto> Handle(GetAccountQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccountDto> HandleCoreAsync(GetAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await accounts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.AccountNotFound();
        return mapper.Map<AccountDto>(account);
    }
}
