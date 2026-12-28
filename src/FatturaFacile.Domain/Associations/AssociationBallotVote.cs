// <copyright file="AssociationBallotVote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Records a cast vote choice in a ballot ("assoc_ballot_votes").
/// </summary>
public sealed class AssociationBallotVote : BaseEnterpriseEntity, ITenantEntity, IAnonymousRecord
{
    /// <summary>Initializes a new instance of the <see cref="AssociationBallotVote"/> class with a random identifier.</summary>
    public AssociationBallotVote()
    {
        AssignId(Guid.NewGuid());
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ballot identifier.</summary>
    public Guid BallotId { get; set; }

    /// <summary>Gets or sets the selected option.</summary>
    public string Choice { get; set; } = string.Empty;

    /// <summary>Gets or sets the participant identifier (null for secret ballots).</summary>
    public Guid? ParticipantId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
