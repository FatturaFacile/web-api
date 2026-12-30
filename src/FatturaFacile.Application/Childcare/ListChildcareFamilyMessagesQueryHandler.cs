// <copyright file="ListChildcareFamilyMessagesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="ListChildcareFamilyMessagesQuery"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="messages">The messages.</param>
/// <param name="protector">The field protection.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ListChildcareFamilyMessagesQueryHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareMessage> messages,
    ISecretProtector protector,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListChildcareFamilyMessagesQuery, IReadOnlyList<ChildcareFamilyMessageDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ChildcareFamilyMessageDto>> Handle(ListChildcareFamilyMessagesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ChildcareFamilyMessageDto>> HandleCoreAsync(ListChildcareFamilyMessagesQuery request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var childIds = (await family.ChildrenAsync(guardian.Id, cancellationToken).ConfigureAwait(false)).Select(c => c.Id).ToList();
        var found = await messages.ListAsync(m => childIds.Contains(m.ChildId), cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        foreach (var message in found.Where(m => m.ReadAt is null && string.Equals(m.Direction, ChildcareMessageDirections.ToFamily, StringComparison.Ordinal)))
        {
            message.ReadAt = now;
            messages.Update(message);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return
        [
            .. found.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id)
                .Select(m => new ChildcareFamilyMessageDto(m.Id, m.ChildId, m.Direction, protector.Unprotect(m.BodyProtected), m.CreatedAt)),
        ];
    }
}
