// <copyright file="SendChildcareMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="SendChildcareMessageCommand"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="messages">The messages.</param>
/// <param name="protector">The field protection.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendChildcareMessageCommandHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareMessage> messages,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendChildcareMessageCommand, ChildcareMessageDto>
{
    /// <inheritdoc/>
    public Task<ChildcareMessageDto> Handle(SendChildcareMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareMessageDto> HandleCoreAsync(SendChildcareMessageCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireCareAsync(cancellationToken).ConfigureAwait(false);
        if (!await children.AnyAsync(c => c.Id == request.ChildId, cancellationToken).ConfigureAwait(false))
        {
            throw ChildcareErrors.NotFound();
        }

        var body = request.Body!.Trim();
        var message = new ChildcareMessage
        {
            ChildId = request.ChildId,
            Direction = ChildcareMessageDirections.ToFamily,
            BodyProtected = protector.Protect(body),
            SenderUserId = currentUser.UserId,
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ChildcareMessageDto(message.Id, message.ChildId, message.Direction, body, message.SenderUserId, message.SenderContactId, message.ReadAt, message.CreatedAt, message.UpdatedAt);
    }
}
