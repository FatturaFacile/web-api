// <copyright file="ContractVersionBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Stores the numbered versions of a contract text (Laravel "RedliningService::addVersion"): the next number, the hash of the
/// text and the negotiation round that is open. The numbering has no transaction lock; the unique index on the number
/// rejects a collision.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="versions">The document versions.</param>
/// <param name="rounds">The negotiation rounds.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ContractVersionBook(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractDocumentVersion> versions,
    IRepository<ContractNegotiationRound> rounds,
    ICurrentUserService currentUser)
{
    /// <summary>Gets the SHA-256 of a text as 64 lowercase hexadecimal characters.</summary>
    /// <param name="body">The text.</param>
    /// <returns>The hash.</returns>
    public static string HashOf(string body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(body)));
    }

    /// <summary>Adds the next version of a contract text; the caller saves.</summary>
    /// <param name="draft">The text and its origin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new version.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    public Task<ContractDocumentVersion> AddAsync(ContractVersionDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return AddCoreAsync(draft, cancellationToken);
    }

    private async Task<ContractDocumentVersion> AddCoreAsync(ContractVersionDraft draft, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(draft.Kind, draft.ContractId, cancellationToken).ConfigureAwait(false);
        var existing = await versions.ListAsync(v => v.ContractKind == draft.Kind && v.ContractId == draft.ContractId, cancellationToken).ConfigureAwait(false);
        var open = (await rounds.ListAsync(r => r.ContractKind == draft.Kind && r.ContractId == draft.ContractId, cancellationToken).ConfigureAwait(false)).FirstOrDefault(r => r.IsOpen);
        var version = new ContractDocumentVersion(draft.Kind, draft.ContractId, (existing.Count == 0 ? 0 : existing.Max(v => v.VersionNo)) + 1, draft.Body, draft.Source, HashOf(draft.Body));
        version.RecordOrigin(open?.Id, currentUser.UserId, draft.Notes, draft.TemplateId, draft.Variables);
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        return version;
    }

}
