// <copyright file="RejectDataSubjectRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="RejectDataSubjectRequestCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class RejectDataSubjectRequestCommandHandler(
    AssociationCapabilityGate gate,
    DataSubjectRequests requests,
    ICurrentUserService currentUser,
    ISecretProtector protector,
    IUnitOfWork unitOfWork,
    TimeProvider timeProvider)
    : IRequestHandler<RejectDataSubjectRequestCommand, DataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<DataSubjectRequestDto> Handle(RejectDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataSubjectRequestDto> HandleCoreAsync(RejectDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var entry = await requests.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        entry.Status = AssociationDataSubjectRequest.RejectedStatus;
        entry.OutcomeProtected = protector.Protect(request.Outcome!);
        entry.HandledBy = currentUser.UserId;
        entry.CompletedAt = timeProvider.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return requests.Present(entry);
    }
}
