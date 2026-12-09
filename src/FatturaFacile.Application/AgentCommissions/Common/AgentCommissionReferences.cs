// <copyright file="AgentCommissionReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Common;

/// <summary>
/// Checks that the records a request points to exist in the company, so that a reference to another company, or to nothing,
/// is refused as a field error.
/// </summary>
/// <param name="representatives">The sales representatives.</param>
/// <param name="profiles">The agent profiles.</param>
/// <param name="categories">The product categories.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="zones">The zones.</param>
public sealed class AgentCommissionReferences(
    IRepository<SalesRepresentative> representatives,
    IRepository<AgentProfile> profiles,
    IRepository<ProductCategory> categories,
    IRepository<Contact> contacts,
    IRepository<CommissionZone> zones)
{
    /// <summary>Requires a sales representative of the company.</summary>
    /// <param name="id">The representative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passes.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is no such representative.</exception>
    public async Task RequireRepresentativeAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await representatives.AnyAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.Selection(AgentCommissionsErrors.RepresentativeInvalid, "sales_representative_id");
        }
    }

    /// <summary>Requires an agent profile of the company.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="code">The code of the problem.</param>
    /// <param name="field">The field of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passes.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is no such profile.</exception>
    public async Task RequireProfileAsync(Guid id, string code, string field, CancellationToken cancellationToken)
    {
        if (!await profiles.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.Selection(code, field);
        }
    }

    /// <summary>Requires the references of a rule that are sent.</summary>
    /// <param name="agentProfileId">The agent profile, when sent.</param>
    /// <param name="productCategoryId">The product category, when sent.</param>
    /// <param name="customerId">The customer, when sent.</param>
    /// <param name="zoneId">The zone, when sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks pass.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A reference does not exist.</exception>
    public async Task RequireRuleReferencesAsync(Guid? agentProfileId, Guid? productCategoryId, Guid? customerId, Guid? zoneId, CancellationToken cancellationToken)
    {
        if (agentProfileId is { } agent)
        {
            await RequireProfileAsync(agent, AgentCommissionsErrors.RuleAgentInvalid, "agent_profile_id", cancellationToken).ConfigureAwait(false);
        }

        if (productCategoryId is { } category && !await categories.AnyAsync(c => c.Id == category, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.Selection(AgentCommissionsErrors.CategoryInvalid, "product_category_id");
        }

        if (customerId is { } customer && !await contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.Selection(AgentCommissionsErrors.CustomerInvalid, "customer_id");
        }

        if (zoneId is { } zone && !await zones.AnyAsync(z => z.Id == zone, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.Selection(AgentCommissionsErrors.ZoneInvalid, "zone_id");
        }
    }
}
