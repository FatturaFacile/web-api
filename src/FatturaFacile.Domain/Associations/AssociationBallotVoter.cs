// <copyright file="AssociationBallotVoter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Records that a participant has voted in a ballot ("assoc_ballot_voters").
/// </summary>
public sealed class AssociationBallotVoter : BaseEnterpriseEntity, ITenantEntity, IAnonymousRecord
{
    /// <summary>Initializes a new instance of the <see cref="AssociationBallotVoter"/> class with a random identifier.</summary>
    public AssociationBallotVoter()
    {
        AssignId(Guid.NewGuid());
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ballot identifier.</summary>
    public Guid BallotId { get; set; }

    /// <summary>Gets or sets the voting participant identifier.</summary>
    public Guid ParticipantId { get; set; }

    /// <summary>Gets or sets the proxy holder participant identifier for non-secret proxy votes.</summary>
    public Guid? CastByParticipantId { get; set; }

    /// <summary>Gets or sets the voting channel ("online" or "in_person").</summary>
    public string Channel { get; set; } = "online";

    /// <summary>Gets or sets when the vote was cast (null for secret ballots).</summary>
    public DateTime? VotedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
