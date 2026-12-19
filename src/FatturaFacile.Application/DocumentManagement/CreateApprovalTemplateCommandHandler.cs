// <copyright file="CreateApprovalTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="CreateApprovalTemplateCommand"/>.</summary>
/// <param name="templates">The approval templates.</param>
/// <param name="access">The access rules.</param>
/// <param name="writer">The step writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateApprovalTemplateCommandHandler(
    IRepository<DmsApprovalTemplate> templates,
    DmsAccess access,
    DmsTemplateWriter writer,
    DmsApprovalPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateApprovalTemplateCommand, DmsApprovalTemplateDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalTemplateDto> Handle(CreateApprovalTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalTemplateDto> HandleCoreAsync(CreateApprovalTemplateCommand command, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var steps = command.Steps ?? [];
        await writer.EnsureApproversAsync(steps, cancellationToken).ConfigureAwait(false);
        var template = new DmsApprovalTemplate
        {
            Name = command.Name!.Trim(),
            DocumentType = string.IsNullOrWhiteSpace(command.DocumentType) ? null : command.DocumentType.Trim(),
            IsActive = command.IsActive ?? true,
        };
        await templates.AddAsync(template, cancellationToken).ConfigureAwait(false);
        await writer.AddStepsAsync(template.Id, steps, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentTemplatesAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
