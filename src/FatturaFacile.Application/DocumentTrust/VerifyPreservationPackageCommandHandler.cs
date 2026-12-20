// <copyright file="VerifyPreservationPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="VerifyPreservationPackageCommand"/>: a failed check is a result (200), not an error.</summary>
/// <param name="packages">The packages.</param>
/// <param name="access">Who may do what.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="logger">The access log.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class VerifyPreservationPackageCommandHandler(
    IRepository<PreservationPackage> packages,
    TrustAccess access,
    PreservationVerifier verifier,
    PreservationAccessLogger logger,
    TrustAudit audit,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<VerifyPreservationPackageCommand, PreservationVerificationDto>
{
    /// <inheritdoc/>
    public Task<PreservationVerificationDto> Handle(VerifyPreservationPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationVerificationDto> HandleCoreAsync(VerifyPreservationPackageCommand request, CancellationToken cancellationToken)
    {
        _ = access.RequireUser();
        var package = await packages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        if (!string.Equals(package.Status, PreservationPackageStatuses.Closed, StringComparison.Ordinal))
        {
            throw TrustErrors.PackageNotClosed();
        }

        var inspection = await verifier.InspectAsync(package, cancellationToken).ConfigureAwait(false);
        var verification = await verifier.RecordAsync(package, inspection, PreservationVerificationTriggers.Manual, cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["result"] = verification.Result, ["failed_items"] = verification.FailedItems };
        await logger.RecordAsync(package.Id, PreservationAccessLogger.VerifyAction, request.IpAddress, details, cancellationToken).ConfigureAwait(false);
        await audit.AppendPackageAsync(TrustAudit.PackageVerified, package, before: null, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PreservationVerificationDto>(verification);
    }
}
