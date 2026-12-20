// <copyright file="PreservationVerification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>One integrity check of a closed preservation package: the manifest and every file were compared with the hashes sealed at closing.</summary>
public sealed class PreservationVerification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the package that was checked.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the result, one of <see cref="PreservationVerificationResults"/>.</summary>
    public string Result { get; set; } = PreservationVerificationResults.Passed;

    /// <summary>Gets or sets what started the check, one of <see cref="PreservationVerificationTriggers"/>.</summary>
    public string Trigger { get; set; } = PreservationVerificationTriggers.Manual;

    /// <summary>Gets or sets a value indicating whether the manifest still matches the hash of the package and its items.</summary>
    public bool ManifestOk { get; set; }

    /// <summary>Gets or sets how many files were checked.</summary>
    public int CheckedItems { get; set; }

    /// <summary>Gets or sets how many files failed.</summary>
    public int FailedItems { get; set; }

    /// <summary>Gets or sets the failures, as a JSON array.</summary>
    public string FailuresJson { get; set; } = "[]";

    /// <summary>Gets or sets when the check ran.</summary>
    public DateTime VerifiedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
