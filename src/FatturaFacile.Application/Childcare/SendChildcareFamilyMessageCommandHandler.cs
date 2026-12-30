// <copyright file="SendChildcareFamilyMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="SendChildcareFamilyMessageCommand"/>.</summary>
/// <param name="family">The family behind the token.</param>
/// <param name="messages">The messages.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SendChildcareFamilyMessageCommandHandler(
    ChildcareFamilyAccess family,
    IRepository<ChildcareMessage> messages,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendChildcareFamilyMessageCommand, ChildcareFamilyMessageReceiptDto>
{
    /// <inheritdoc/>
    public Task<ChildcareFamilyMessageReceiptDto> Handle(SendChildcareFamilyMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareFamilyMessageReceiptDto> HandleCoreAsync(SendChildcareFamilyMessageCommand request, CancellationToken cancellationToken)
    {
        var guardian = await family.ResolveAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var child = await family.ChildAsync(guardian.Id, request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var message = new ChildcareMessage
        {
            ChildId = child.Id,
            Direction = ChildcareMessageDirections.FromFamily,
            BodyProtected = protector.Protect(request.Body!.Trim()),
            SenderContactId = guardian.Id,
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ChildcareFamilyMessageReceiptDto(message.Id);
    }
}
