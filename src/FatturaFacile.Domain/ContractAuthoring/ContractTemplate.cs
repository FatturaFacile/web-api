// <copyright file="ContractTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// A contract template (table "contract_templates"): ordered clauses of the library and the declared variables.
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
    public string Name { get; private set; }

    /// <summary>Gets the kind of contract the template applies to, or null when it applies to both.</summary>
    public string? ContractKind { get; private set; }

    /// <summary>Gets the state, see <see cref="ContractTemplateStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the declared variables as JSON, or null.</summary>
    public string? Variables { get; private set; }

    /// <summary>Gets a value indicating whether the template can be assembled.</summary>
    public bool IsActive => string.Equals(Status, ContractTemplateStatuses.Active, StringComparison.Ordinal);

    /// <summary>Replaces the fields of the template that are given.</summary>
    /// <param name="name">The new name, or null to keep it.</param>
    /// <param name="changeKind">Whether the kind of contract changes.</param>
    /// <param name="contractKind">The new kind (customer, supplier or null for both), used when <paramref name="changeKind"/> is true.</param>
    /// <param name="status">The new state, or null to keep it.</param>
    /// <param name="changeVariables">Whether the variables change.</param>
    /// <param name="variables">The new variables as JSON, or null, used when <paramref name="changeVariables"/> is true.</param>
    /// <exception cref="ArgumentOutOfRangeException">The kind or the state is not accepted.</exception>
    public void Revise(string? name, bool changeKind, string? contractKind, string? status, bool changeVariables, string? variables)
    {
        if (name is not null)
        {
            Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        }

        if (changeKind)
        {
            ContractKind = contractKind is null || ContractKinds.All.Contains(contractKind, StringComparer.Ordinal)
                ? contractKind
                : throw new ArgumentOutOfRangeException(nameof(contractKind), contractKind, "The value is not accepted.");
        }

        if (status is not null)
        {
            Status = ContractTemplateStatuses.All.Contains(status, StringComparer.Ordinal)
                ? status
                : throw new ArgumentOutOfRangeException(nameof(status), status, "The value is not accepted.");
        }

        if (changeVariables)
        {
            Variables = variables;
        }
    }

    /// <summary>Sets the company of the template.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
