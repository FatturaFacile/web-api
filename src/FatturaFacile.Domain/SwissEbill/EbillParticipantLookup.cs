// <copyright file="EbillParticipantLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// A cached answer of the participant directory ("ebill_participant_lookups"). The identifier is kept only as a hash.
/// </summary>
public sealed class EbillParticipantLookup : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EbillParticipantLookup"/> class.
    /// </summary>
    /// <param name="lookupType">The kind of identifier, one of <see cref="EbillLookupTypes"/>.</param>
    /// <param name="lookupKeyHash">The hash of the identifier.</param>
    public EbillParticipantLookup(string lookupType, string lookupKeyHash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lookupType);
        ArgumentException.ThrowIfNullOrWhiteSpace(lookupKeyHash);
        LookupType = lookupType;
        LookupKeyHash = lookupKeyHash;
    }

    private EbillParticipantLookup()
    {
    }

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the kind of identifier.</summary>
    public string LookupType { get; } = string.Empty;

    /// <summary>Gets the hash of the identifier.</summary>
    public string LookupKeyHash { get; } = string.Empty;

    /// <summary>Gets a value indicating whether a participant was found.</summary>
    public bool Found { get; private set; }

    /// <summary>Gets the participant found.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Result { get; private set; }

    /// <summary>Gets when the directory was asked.</summary>
    public DateTime FetchedAt { get; private set; }

    /// <summary>Gets until when the answer is reused.</summary>
    public DateTime ExpiresAt { get; private set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records an answer of the directory.
    /// </summary>
    /// <param name="result">The participant, or <see langword="null"/> when none matches.</param>
    /// <param name="fetchedAt">When the directory was asked.</param>
    /// <param name="expiresAt">Until when the answer is reused.</param>
    public void Record(IReadOnlyDictionary<string, JsonElement>? result, DateTime fetchedAt, DateTime expiresAt)
    {
        Found = result is not null;
        Result = result;
        FetchedAt = fetchedAt;
        ExpiresAt = expiresAt;
    }

    /// <summary>
    /// Determines whether the answer may still be reused.
    /// </summary>
    /// <param name="now">The current instant.</param>
    /// <returns><see langword="true"/> before the expiry.</returns>
    public bool IsFresh(DateTime now) => ExpiresAt > now;
}
