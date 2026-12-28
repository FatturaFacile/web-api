// <copyright file="GetEnrolmentApplicationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Handles <see cref="GetEnrolmentApplicationQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="applications">The applications.</param>
/// <param name="uploads">The uploads.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetEnrolmentApplicationQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationEnrolmentApplication> applications,
    IRepository<AssociationEnrolmentUpload> uploads,
    ISecretProtector protector)
    : IRequestHandler<GetEnrolmentApplicationQuery, EnrolmentApplicationDto>
{
    /// <inheritdoc/>
    public Task<EnrolmentApplicationDto> Handle(GetEnrolmentApplicationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EnrolmentApplicationDto> HandleCoreAsync(GetEnrolmentApplicationQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var application = await applications.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Application not found.");
        var files = await uploads.ListAsync(u => u.ApplicationId == application.Id, cancellationToken).ConfigureAwait(false);
        using var payload = JsonDocument.Parse(protector.Unprotect(application.PayloadProtected));
        return EnrolmentApplicationMapping.ToDto(application) with
        {
            Payload = payload.RootElement.Clone(),
            Uploads = [.. files.OrderBy(u => u.Id).Select(u => new EnrolmentUploadDto(u.Id, u.FormDocumentId, u.OriginalName, u.MimeType, u.Size))],
        };
    }
}
