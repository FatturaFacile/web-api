// <copyright file="ReceiveDataSubjectRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="ReceiveDataSubjectRequestCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="members">The people.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class ReceiveDataSubjectRequestCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationDataSubjectRequest> requests,
    IRepository<AssociationMember> members,
    DataSubjectRequests presenter,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<ReceiveDataSubjectRequestCommand, DataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<DataSubjectRequestDto> Handle(ReceiveDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataSubjectRequestDto> HandleCoreAsync(ReceiveDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        if (request.MemberId is { } memberId && !await members.AnyAsync(m => m.Id == memberId, cancellationToken).ConfigureAwait(false))
        {
            throw new ValidationException([new ValidationFailure("member_id", "The selected value does not exist.")]);
        }

        var received = (request.ReceivedAt ?? timeProvider.GetUtcNow()).UtcDateTime;
        var entry = new AssociationDataSubjectRequest
        {
            Kind = request.Kind!,
            MemberId = request.MemberId,
            RequesterNameProtected = protector.Protect(request.RequesterName!),
            RequesterContactProtected = string.IsNullOrWhiteSpace(request.RequesterContact) ? null : protector.Protect(request.RequesterContact),
            DetailsProtected = string.IsNullOrWhiteSpace(request.Details) ? null : protector.Protect(request.Details),
            ReceivedAt = received,
            DueOn = DateOnly.FromDateTime(received).AddMonths(1),
        };
        await requests.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(entry);
    }
}
