// <copyright file="ExtendDataSubjectRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Handles <see cref="ExtendDataSubjectRequestCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="requests">The requests.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExtendDataSubjectRequestCommandHandler(
    AssociationCapabilityGate gate,
    DataSubjectRequests requests,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExtendDataSubjectRequestCommand, DataSubjectRequestDto>
{
    /// <inheritdoc/>
    public Task<DataSubjectRequestDto> Handle(ExtendDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataSubjectRequestDto> HandleCoreAsync(ExtendDataSubjectRequestCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var entry = await requests.RequireOpenAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (entry.ExtendedDueOn is not null)
        {
            throw AssociationErrors.Conflict("association_privacy.already_extended", "The deadline has already been extended.");
        }

        entry.Status = AssociationDataSubjectRequest.ExtendedStatus;
        entry.ExtensionReason = request.Reason;
        entry.ExtendedDueOn = entry.DueOn.AddMonths(2);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return requests.Present(entry);
    }
}
