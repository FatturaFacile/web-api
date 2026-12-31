// <copyright file="GenerateAssociationDonorCertificatesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The certificates to issue.</summary>
public sealed record GenerateAssociationDonorCertificatesPayload
{
    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the donors, all when not given.</summary>
    public IReadOnlyList<Guid>? DonorIds { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public DateOnly? IssuedOn { get; init; }
}
