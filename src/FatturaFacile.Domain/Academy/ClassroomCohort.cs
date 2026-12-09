// <copyright file="ClassroomCohort.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// A class of students led by a teacher. Students join with the join code.
/// </summary>
public sealed class ClassroomCohort : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The maximum length of the join code.</summary>
    public const int JoinCodeMaxLength = 12;

    /// <summary>
    /// Initializes a new instance of the <see cref="ClassroomCohort"/> class.
    /// </summary>
    /// <param name="teacherId">The teacher.</param>
    /// <param name="name">The name.</param>
    /// <param name="joinCode">The join code.</param>
    public ClassroomCohort(Guid teacherId, string name, string joinCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(joinCode);
        TeacherId = teacherId;
        Name = name;
        JoinCode = joinCode;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the teacher.</summary>
    public Guid TeacherId { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the join code.</summary>
    public string JoinCode { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
