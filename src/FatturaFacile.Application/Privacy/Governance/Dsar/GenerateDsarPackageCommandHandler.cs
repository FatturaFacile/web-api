// <copyright file="GenerateDsarPackageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Handles <see cref="GenerateDsarPackageCommand"/> (Laravel "GenerateDsarPortablePackageHandler"): the identity of the
/// requester must be verified first (422).
/// </summary>
/// <param name="requests">The request repository.</param>
/// <param name="subjectData">The personal data of the subject.</param>
/// <param name="builder">The package builder.</param>
/// <param name="store">The artifact store.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class GenerateDsarPackageCommandHandler(
    IRepository<DsarRequest> requests,
    IDsarSubjectData subjectData,
    DsarPackageBuilder builder,
    IPrivacyArtifactStore store,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    DsarRequestAssembler assembler)
    : IRequestHandler<GenerateDsarPackageCommand, DsarRequestDto>
{
    /// <inheritdoc/>
    public Task<DsarRequestDto> Handle(GenerateDsarPackageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<DsarRequestDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var dsar = await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DsarRequest), id);
        if (dsar.IdentityVerifiedAt is null)
        {
            throw new BusinessRuleViolationException("dsar_identity_not_verified", "The identity of the requester must be verified before the data are exported.");
        }

        var export = await subjectData.ExportAsync(dsar.SubjectType, dsar.SubjectEntityId, cancellationToken).ConfigureAwait(false);
        var content = builder.Build(dsar, export, clock.UtcNow);
        var path = $"privacy/dsar/{dsar.TenantId?.ToString("D") ?? "global"}/{dsar.RequestNumber}.zip";
        await store.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        dsar.SetPackage(DsarRequest.PackageReady, path);
        requests.Update(dsar);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return assembler.Assemble(dsar);
    }
}
