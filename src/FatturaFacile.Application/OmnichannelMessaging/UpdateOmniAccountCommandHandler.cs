// <copyright file="UpdateOmniAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="UpdateOmniAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="rules">The account rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOmniAccountCommandHandler(IRepository<OmniMessagingAccount> accounts, OmniAccounts rules, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOmniAccountCommand, OmniAccountDto>
{
    /// <inheritdoc/>
    public Task<OmniAccountDto> Handle(UpdateOmniAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniAccountDto> HandleCoreAsync(UpdateOmniAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        rules.Apply(account, request.Input);
        accounts.Update(account);
        await rules.SettleDefaultAsync(account, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OmniAccountDto>(account);
    }
}
