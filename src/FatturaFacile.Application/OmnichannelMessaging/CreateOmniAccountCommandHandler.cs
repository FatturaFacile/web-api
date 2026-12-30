// <copyright file="CreateOmniAccountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="CreateOmniAccountCommand"/>.</summary>
/// <param name="accounts">The accounts.</param>
/// <param name="rules">The account rules.</param>
/// <param name="defaults">The standard templates.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOmniAccountCommandHandler(IRepository<OmniMessagingAccount> accounts, OmniAccounts rules, OmniDefaultTemplates defaults, IMapper mapper, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOmniAccountCommand, OmniAccountDto>
{
    /// <inheritdoc/>
    public Task<OmniAccountDto> Handle(CreateOmniAccountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniAccountDto> HandleCoreAsync(CreateOmniAccountCommand request, CancellationToken cancellationToken)
    {
        var account = new OmniMessagingAccount { ChannelType = request.Input.ChannelType! };
        rules.Apply(account, request.Input);
        rules.EnsureWebhookSecret(account);
        await accounts.AddAsync(account, cancellationToken).ConfigureAwait(false);
        await rules.SettleDefaultAsync(account, cancellationToken).ConfigureAwait(false);
        await defaults.ProvisionAsync(account.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<OmniAccountDto>(account);
    }
}
