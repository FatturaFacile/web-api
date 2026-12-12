// <copyright file="WmsOperatorClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The serialization point of the task claims of one operator, table "wms_operator_claims": two claims of the same operator
/// that run at the same moment collide on this row (same identifier on insert, same version on update), whatever the database
/// engine, instead of the transaction lock of Laravel.
/// </summary>
public sealed class WmsOperatorClaim : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsOperatorClaim"/> class with the identifier derived from the company and the operator.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="companyId">The company.</param>
    /// <param name="userId">The operator.</param>
    public WmsOperatorClaim(Guid? tenantId, Guid? companyId, Guid userId)
    {
        AssignId(KeyOf(tenantId, companyId, userId));
        TenantId = tenantId;
        CompanyId = companyId;
        UserId = userId;
    }

    /// <summary>Initializes a new instance of the <see cref="WmsOperatorClaim"/> class for the persistence layer.</summary>
    private WmsOperatorClaim()
    {
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <inheritdoc/>
    public int LockVersion { get; }

    /// <summary>Gets the operator.</summary>
    public Guid UserId { get; }

    /// <summary>Gets when the operator last claimed a task.</summary>
    public DateTime ClaimedAt { get; private set; }

    /// <summary>Gives the identifier of the row of an operator.</summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="companyId">The company.</param>
    /// <param name="userId">The operator.</param>
    /// <returns>The identifier.</returns>
    public static Guid KeyOf(Guid? tenantId, Guid? companyId, Guid userId)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes($"{tenantId:N}|{companyId:N}|{userId:N}"));
        return new Guid(hash.AsSpan(0, 16));
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Records a claim.</summary>
    /// <param name="at">The current UTC time.</param>
    public void Claim(DateTime at) => ClaimedAt = at;
}
