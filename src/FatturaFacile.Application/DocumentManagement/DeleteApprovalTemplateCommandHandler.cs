// <copyright file="DeleteApprovalTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Handles <see cref="DeleteApprovalTemplateCommand"/>.</summary>
/// <param name="templates">The approval templates.</param>
/// <param name="requests">The approval requests.</param>
/// <param name="access">The access rules.</param>
/// <param name="writer">The step writer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteApprovalTemplateCommandHandler(
    IRepository<DmsApprovalTemplate> templates,
    IRepository<DmsApprovalRequest> requests,
    DmsAccess access,
    DmsTemplateWriter writer,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteApprovalTemplateCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteApprovalTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteApprovalTemplateCommand command, CancellationToken cancellationToken)
    {
        _ = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var template = await templates.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw DmsErrors.ApprovalTemplateNotFound();
        var id = template.Id;
        if (await requests.AnyAsync(r => r.TemplateId == id && r.Status == DmsApprovalStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw DmsErrors.TemplateInUse();
        }

        await writer.RemoveStepsAsync(id, cancellationToken).ConfigureAwait(false);
        templates.Remove(template);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
