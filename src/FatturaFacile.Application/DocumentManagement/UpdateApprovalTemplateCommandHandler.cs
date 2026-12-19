// <copyright file="UpdateApprovalTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="UpdateApprovalTemplateCommand"/>.</summary>
/// <param name="templates">The approval templates.</param>
/// <param name="requests">The approval requests.</param>
/// <param name="access">The access rules.</param>
/// <param name="writer">The step writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateApprovalTemplateCommandHandler(
    IRepository<DmsApprovalTemplate> templates,
    IRepository<DmsApprovalRequest> requests,
    DmsAccess access,
    DmsTemplateWriter writer,
    DmsApprovalPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateApprovalTemplateCommand, DmsApprovalTemplateDto>
{
    /// <inheritdoc/>
    public Task<DmsApprovalTemplateDto> Handle(UpdateApprovalTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DmsApprovalTemplateDto> HandleCoreAsync(UpdateApprovalTemplateCommand command, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var template = await templates.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsErrors.ApprovalTemplateNotFound();
        if (command.Steps is { } steps)
        {
            var id = template.Id;
            if (await requests.AnyAsync(r => r.TemplateId == id && r.Status == DmsApprovalStatuses.Pending, cancellationToken).ConfigureAwait(false))
            {
                throw DmsErrors.TemplateInUse();
            }

            await writer.EnsureApproversAsync(steps, cancellationToken).ConfigureAwait(false);
            await writer.RemoveStepsAsync(template.Id, cancellationToken).ConfigureAwait(false);
            await writer.AddStepsAsync(template.Id, steps, cancellationToken).ConfigureAwait(false);
        }

        if (command.Name is { HasValue: true, Value: { } name })
        {
            template.Name = name.Trim();
        }

        if (command.DocumentType.HasValue)
        {
            template.DocumentType = string.IsNullOrWhiteSpace(command.DocumentType.Value) ? null : command.DocumentType.Value.Trim();
        }

        if (command.IsActive is { } active)
        {
            template.IsActive = active;
        }

        templates.Update(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await presenter.PresentTemplatesAsync([template], cancellationToken).ConfigureAwait(false))[0];
    }
}
