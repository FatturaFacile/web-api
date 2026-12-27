// <copyright file="UpdateOmniTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="UpdateOmniTemplateCommand"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="rules">The template rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateOmniTemplateCommandHandler(IRepository<OmniMessageTemplate> templates, OmniTemplates rules, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateOmniTemplateCommand, OmniTemplateDto>
{
    /// <inheritdoc/>
    public Task<OmniTemplateDto> Handle(UpdateOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniTemplateDto> HandleCoreAsync(UpdateOmniTemplateCommand request, CancellationToken cancellationToken)
    {
        var template = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var before = (template.BodyText, template.HeaderMediaType, template.ButtonsJson, template.LocaleCode);
        OmniTemplates.Apply(template, request.Input);
        var textChanged = before != (template.BodyText, template.HeaderMediaType, template.ButtonsJson, template.LocaleCode);
        if (textChanged && request.Input.ApprovalStatus is null && string.Equals(template.ApprovalStatus, OmniApprovalStatuses.Approved, StringComparison.Ordinal))
        {
            template.ApprovalStatus = OmniApprovalStatuses.Draft;
        }

        await rules.EnsureUniqueAsync(template, cancellationToken).ConfigureAwait(false);
        templates.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await rules.PresentAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
