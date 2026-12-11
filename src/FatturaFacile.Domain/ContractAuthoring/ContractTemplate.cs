// <copyright file="ContractTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A contract template (table "contract_templates"): ordered clauses of the library and the declared variables. The template
/// routes arrive in a later slice; the entity is read here to assemble a contract text.
/// </summary>
public sealed class ContractTemplate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ContractTemplate"/> class.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="contractKind">The kind of contract it applies to, or null for both.</param>
    /// <param name="status">The state, see <see cref="ContractTemplateStatuses"/>.</param>
    /// <param name="variables">The declared variables as JSON ({key, label, required, default} entries), or null.</param>
    public ContractTemplate(string name, string? contractKind, string status, string? variables)
    {
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        ContractKind = contractKind is null || ContractKinds.All.Contains(contractKind, StringComparer.Ordinal)
            ? contractKind
            : throw new ArgumentOutOfRangeException(nameof(contractKind), contractKind, "The value is not accepted.");
        Status = ContractTemplateStatuses.All.Contains(status, StringComparer.Ordinal)
            ? status
            : throw new ArgumentOutOfRangeException(nameof(status), status, "The value is not accepted.");
        Variables = variables;
    }

    private ContractTemplate()
    {
        Name = string.Empty;
        Status = ContractTemplateStatuses.Draft;
    }

    /// <summary>Gets the company the template belongs to.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the name.</summary>
    public string Name { get; }

    /// <summary>Gets the kind of contract the template applies to, or null when it applies to both.</summary>
    public string? ContractKind { get; }

    /// <summary>Gets the state, see <see cref="ContractTemplateStatuses"/>.</summary>
    public string Status { get; }

    /// <summary>Gets the declared variables as JSON, or null.</summary>
    public string? Variables { get; }

    /// <summary>Gets a value indicating whether the template can be assembled.</summary>
    public bool IsActive => string.Equals(Status, ContractTemplateStatuses.Active, StringComparison.Ordinal);

    /// <summary>Sets the company of the template.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
