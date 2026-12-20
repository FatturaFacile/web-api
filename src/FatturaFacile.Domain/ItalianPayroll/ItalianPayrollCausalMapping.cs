// <copyright file="ItalianPayrollCausalMapping.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The code a consultant format uses for an attendance causal code.</summary>
public sealed class ItalianPayrollCausalMapping : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consultant format, one of <see cref="ItalianPayrollConsultantFormats"/>.</summary>
    public string ConsultantFormat { get; set; } = string.Empty;

    /// <summary>Gets or sets the causal code, one of <see cref="ItalianPayrollCausalCodes"/>.</summary>
    public string CausalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the consultant.</summary>
    public string ExternalCode { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
