// <copyright file="ListChildcareMessagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareMessagesQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="messages">The messages.</param>
/// <param name="protector">The field protection.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListChildcareMessagesQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareMessage> messages,
    ISecretProtector protector,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListChildcareMessagesQuery, IReadOnlyList<ChildcareMessageDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareMessageDto>> Handle(ListChildcareMessagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareMessageDto>> HandleCoreAsync(ListChildcareMessagesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var found = await messages.ListAsync(m => m.ChildId == request.ChildId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var message in found.Where(m => m.ReadAt is null && string.Equals(m.Direction, ChildcareMessageDirections.FromFamily, StringComparison.Ordinal)))
        {
            message.ReadAt = now;
            messages.Update(message);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).Select(m => new ChildcareMessageDto(
                m.Id,
                m.ChildId,
                m.Direction,
                protector.Unprotect(m.BodyProtected),
                m.SenderUserId,
                m.SenderContactId,
                m.ReadAt,
                m.CreatedAt,
                m.UpdatedAt)),
        ];
    }
}
