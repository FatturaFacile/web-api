// <copyright file="CreateOmniTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="CreateOmniTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOmniTemplateCommandHandler(IRepository<OmniMessageTemplate> templates, IRepository<OmniMessagingAccount> accounts, OmniTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOmniTemplateCommand, OmniTemplateDto>
{
    /// <inheritdoc/>
    public Task<OmniTemplateDto> Handle(CreateOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniTemplateDto> HandleCoreAsync(CreateOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        var accountId = request.Input.AccountId!.Value;
        if (!await accounts.AnyAsync(a => a.Id == accountId, cancellationToken).ConfigureAwait(false))
        {
            throw OmniErrors.UnknownAccount();
        }

        var template = new OmniMessageTemplate { AccountId = accountId };
        OmniTemplates.Apply(template, request.Input);
        await rules.EnsureUniqueAsync(template, cancellationToken).ConfigureAwait(false);
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await rules.PresentAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
