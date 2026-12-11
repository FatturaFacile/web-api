// <copyright file="ContractTemplateClause.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A clause placed in a template at a position (table "contract_template_clauses"), optionally left out when assembling.
/// </summary>
public sealed class ContractTemplateClause : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ContractTemplateClause"/> class.
    /// </summary>
    /// <param name="templateId">The template.</param>
    /// <param name="clauseId">The clause of the library.</param>
    /// <param name="position">The position in the text, from 1.</param>
    /// <param name="isOptional">Whether the clause is left out unless the caller asks for it.</param>
    public ContractTemplateClause(Guid templateId, Guid clauseId, int position, bool isOptional)
    {
        TemplateId = templateId;
        ClauseId = clauseId;
        Position = position >= 1 ? position : throw new ArgumentOutOfRangeException(nameof(position), position, "The position starts at 1.");
        IsOptional = isOptional;
    }

    private ContractTemplateClause()
    {
    }

    /// <summary>Gets the company the row belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the template.</summary>
    public Guid TemplateId { get; }

    /// <summary>Gets the clause of the library.</summary>
    public Guid ClauseId { get; }

    /// <summary>Gets the position in the text.</summary>
    public int Position { get; }

    /// <summary>Gets a value indicating whether the clause is left out unless the caller asks for it.</summary>
    public bool IsOptional { get; }

    /// <summary>Sets the company of the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
