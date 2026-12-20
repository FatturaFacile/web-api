// <copyright file="ExecuteDisposalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>
/// Handles <see cref="ExecuteDisposalCommand"/>: the package is assessed again, its manifest and file list are kept in a
/// disposal record, its items are removed and the files are destroyed once the change is saved.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="items">The items.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="disposals">The disposals.</param>
/// <param name="access">Who may do what.</param>
/// <param name="assessor">The disposal assessor.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="vault">The vault.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteDisposalCommandHandler(
    IRepository<PreservationPackage> packages,
    IRepository<PreservationItem> items,
    IRepository<PreservationDisposalProposal> proposals,
    IRepository<PreservationDisposal> disposals,
    TrustAccess access,
    DisposalAssessor assessor,
    DisposalPresenter presenter,
    TrustAudit audit,
    IDmsVault vault,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteDisposalCommand, DisposalDto>
{
    /// <inheritdoc/>
    public Task<DisposalDto> Handle(ExecuteDisposalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DisposalDto> HandleCoreAsync(ExecuteDisposalCommand request, CancellationToken cancellationToken)
    {
        var userId = await access.RequireManagerAsync(cancellationToken).ConfigureAwait(false);
        var proposal = await proposals.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.ProposalNotFound();
        if (!string.Equals(proposal.Status, PreservationProposalStatuses.Approved, StringComparison.Ordinal) || proposal.DecidedBy is not { } approver)
        {
            throw TrustErrors.ProposalNotApproved();
        }

        var package = await packages.GetByIdAsync(proposal.PackageId, cancellationToken).ConfigureAwait(false) ?? throw TrustErrors.PackageNotFound();
        var assessment = await assessor.RequireEligibleAsync(package, proposal.Id, cancellationToken).ConfigureAwait(false);
        var packageId = package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var files = rows.ConvertAll(i => new DisposalFileDto(i.Sequence, i.FileName, i.Sha256, i.SizeBytes));
        var manifest = string.IsNullOrWhiteSpace(package.ManifestJson) ? PreservationJson.Write(files) : package.ManifestJson;
        var now = clock.UtcNow;
        var disposal = new PreservationDisposal
        {
            PackageId = package.Id,
            ProposalId = proposal.Id,
            DocumentClass = package.DocumentClass,
            PackageName = package.Name,
            ItemsCount = rows.Count,
            TotalBytes = rows.Sum(i => i.SizeBytes),
            RetentionUntil = assessment.ExpiryDate,
            ExpiryDate = assessment.ExpiryDate,
            ManifestSha256 = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(manifest))),
            ManifestJson = manifest,
            FilesJson = PreservationJson.Write(files),
            ProposedBy = proposal.ProposedBy,
            ApprovedBy = approver,
            ExecutedBy = userId,
            ExecutedAt = now,
        };
        await disposals.AddAsync(disposal, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            items.Remove(row);
        }

        package.Status = PreservationPackageStatuses.Disposed;
        packages.Update(package);
        proposal.Status = PreservationProposalStatuses.Executed;
        proposal.ExecutedBy = userId;
        proposal.ExecutedAt = now;
        proposals.Update(proposal);
        await audit.AppendProposalAsync(
            TrustAudit.DisposalExecuted,
            proposal,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = PreservationProposalStatuses.Approved },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = proposal.Status, ["package_id"] = package.Id, ["items"] = rows.Count, ["manifest_sha256"] = disposal.ManifestSha256 },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await vault.DeleteAsync(row.StoragePath).ConfigureAwait(false);
        }

        return presenter.Disposal(disposal);
    }
}
