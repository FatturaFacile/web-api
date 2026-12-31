// <copyright file="DataSubjectRequests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Finds and presents the requests of the data subjects.</summary>
/// <param name="requests">The requests.</param>
/// <param name="protector">The field protection.</param>
public sealed class DataSubjectRequests(IRepository<AssociationDataSubjectRequest> requests, ISecretProtector protector)
{
    private static readonly string[] OpenStatuses =
        [AssociationDataSubjectRequest.ReceivedStatus, AssociationDataSubjectRequest.InProgressStatus, AssociationDataSubjectRequest.ExtendedStatus];

    /// <summary>Gets a request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored request.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The request does not exist.</exception>
    public async Task<AssociationDataSubjectRequest> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Data subject request not found.");

    /// <summary>Gets a request that is still open.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored request.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The request is closed.</exception>
    public async Task<AssociationDataSubjectRequest> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return OpenStatuses.Contains(request.Status, StringComparer.Ordinal)
            ? request
            : throw AssociationErrors.Conflict("association_privacy.request_closed", "The request is already closed.");
    }

    /// <summary>Presents a request with its protected fields revealed.</summary>
    /// <param name="request">The request.</param>
    /// <returns>The data.</returns>
    public DataSubjectRequestDto Present(AssociationDataSubjectRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return new DataSubjectRequestDto
        {
            Id = request.Id,
            Kind = request.Kind,
            Status = request.Status,
            MemberId = request.MemberId,
            RequesterName = protector.Reveal(request.RequesterNameProtected),
            RequesterContact = protector.Reveal(request.RequesterContactProtected),
            Details = protector.Reveal(request.DetailsProtected),
            Outcome = protector.Reveal(request.OutcomeProtected),
            ReceivedAt = DateTime.SpecifyKind(request.ReceivedAt, DateTimeKind.Utc),
            DueOn = request.DueOn,
            ExtendedDueOn = request.ExtendedDueOn,
            ExtensionReason = request.ExtensionReason,
            ErasureReport = request.ErasureReport is null ? null : JsonSerializer.Deserialize<ErasureReportDto>(request.ErasureReport),
            HandledBy = request.HandledBy,
            CompletedAt = request.CompletedAt is { } completed ? DateTime.SpecifyKind(completed, DateTimeKind.Utc) : null,
        };
    }
}
