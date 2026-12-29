// <copyright file="AdmitChildcareChildCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="AdmitChildcareChildCommand"/>.</summary>
/// <param name="gate">The areas of the module.</param>
/// <param name="children">The children.</param>
/// <param name="writer">The child writer.</param>
/// <param name="presenter">The record presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class AdmitChildcareChildCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    ChildcareChildWriter writer,
    ChildcareChildPresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<AdmitChildcareChildCommand, ChildcareChildDto>
{
    /// <inheritdoc/>
    public Task<ChildcareChildDto> Handle(AdmitChildcareChildCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareChildDto> HandleCoreAsync(AdmitChildcareChildCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var child = await children.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        if (!string.Equals(child.Status, ChildcareChildStatuses.Waiting, StringComparison.Ordinal))
        {
            throw ChildcareErrors.RuleViolation("childcare.not_waiting", "Only a child on the waiting list can be admitted.");
        }

        var target = request.GroupId ?? child.GroupId;
        await writer.RequirePlaceAsync(target, child.Id, cancellationToken).ConfigureAwait(false);
        child.Status = ChildcareChildStatuses.Active;
        child.GroupId = target;
        child.EnrolledOn = request.EnrolledOn ?? DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        children.Update(child);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(child, cancellationToken).ConfigureAwait(false);
    }
}
