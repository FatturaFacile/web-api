// <copyright file="UpdateChildcareChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="UpdateChildcareChildCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="writer">The child writer.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateChildcareChildCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareChildWriter writer,
    ChildcareChildPresenter presenter,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateChildcareChildCommand, ChildcareChildDto>
{
    /// <inheritdoc/>
    public Task<ChildcareChildDto> Handle(UpdateChildcareChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildDto> HandleCoreAsync(UpdateChildcareChildCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var child = await children.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        var status = request.Fields.Status.Or(fallback: null) ?? child.Status;
        var groupId = request.Fields.GroupId.Or(child.GroupId);
        var active = string.Equals(status, ChildcareChildStatuses.Active, StringComparison.Ordinal);
        if (active && (groupId != child.GroupId || !string.Equals(child.Status, ChildcareChildStatuses.Active, StringComparison.Ordinal)))
        {
            await writer.RequirePlaceAsync(groupId, child.Id, cancellationToken).ConfigureAwait(false);
        }

        await writer.ApplyAsync(child, request.Fields, cancellationToken).ConfigureAwait(false);
        children.Update(child);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(child, cancellationToken).ConfigureAwait(false);
    }
}
