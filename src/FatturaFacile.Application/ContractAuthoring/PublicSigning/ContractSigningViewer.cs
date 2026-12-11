// <copyright file="ContractSigningViewer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.PublicSigning;

/// <summary>
/// Builds what the holder of a signing link sees (Laravel "PublicSigningService::view").
/// </summary>
/// <param name="gate">The door of the signing page.</param>
/// <param name="workflow">The signature workflow.</param>
/// <param name="versions">The document versions.</param>
/// <param name="calendar">The calendar of the company of the request.</param>
public sealed class ContractSigningViewer(
    ContractSigningGate gate,
    ContractSignatureWorkflow workflow,
    IRepository<ContractDocumentVersion> versions,
    ITenantCalendar calendar)
{
    /// <summary>Opens the link and builds the page.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The link is not valid.</exception>
    public Task<PublicContractSigningDto> ViewAsync(string? token, CancellationToken cancellationToken) =>
        ViewCoreAsync(token, cancellationToken);

    private async Task<PublicContractSigningDto> ViewCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var link = await gate.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var request = link.Request;
        var signer = link.Signer;
        var people = await workflow.SignersAsync(request, cancellationToken).ConfigureAwait(false);
        var version = await versions.GetByIdAsync(request.DocumentVersionId, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);

        var sent = string.Equals(request.Status, ContractSignatureStatuses.Sent, StringComparison.Ordinal);
        var expired = sent && request.ExpiresOn is { } day && today > day;
        var inOrder = string.Equals(request.OrderMode, ContractSignatureOrderModes.Sequential, StringComparison.Ordinal);
        var waiting = inOrder && people.Any(other => other.Position < signer.Position && !string.Equals(other.Status, ContractSigner.SignedStatus, StringComparison.Ordinal));
        var canSign = sent && !expired && string.Equals(signer.Status, ContractSigner.NotifiedStatus, StringComparison.Ordinal) && !waiting;
        return new PublicContractSigningDto(
            expired ? ContractSignatureStatuses.Expired : request.Status,
            signer.Status,
            signer.Name,
            canSign,
            waiting,
            request.ExpiresOn,
            request.DocumentHash,
            version?.Body ?? string.Empty,
            link.CompanyName,
            [.. people.Select(p => new PublicContractSignerDto(p.Name, p.Position, p.Status))]);
    }
}
