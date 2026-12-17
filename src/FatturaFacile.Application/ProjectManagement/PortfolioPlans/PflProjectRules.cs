// <copyright file="PflProjectRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>The validation of portfolio projects.</summary>
/// <param name="projects">The portfolio projects.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="memberships">The members of the tenant.</param>
/// <param name="tenants">The current tenant.</param>
public sealed class PflProjectRules(
    IRepository<PflProject> projects,
    IRepository<Contact> contacts,
    IRepository<CostCenter> costCenters,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    /// <summary>Checks the shape of the fields.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="code">Whether the code must, may or need only when sent be filled.</param>
    /// <param name="rest">The same for name, type and billing model.</param>
    public static void Check(ICollection<ValidationFailure> failures, PflProjectFields fields, Presence code, Presence rest)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ContractRules.Text(failures, "project_code", fields.ProjectCode, code, 50);
        ContractRules.Text(failures, "name", fields.Name, rest, 255);
        ContractRules.OneOf(failures, "project_type", fields.ProjectType, rest, PflVocabulary.ProjectTypes);
        ContractRules.OneOf(failures, "billing_model", fields.BillingModel, rest, PflVocabulary.BillingModels);
        ContractRules.OneOf(failures, "status", fields.Status, Presence.RequiredWhenSent, PflVocabulary.ProjectStatuses);
        ContractRules.OneOf(failures, "pa_document_type", fields.PaDocumentType, Presence.Optional, PflVocabulary.PaDocumentTypes);
        ContractRules.Text(failures, "description", fields.Description, Presence.Optional, 10_000);
        ContractRules.Text(failures, "cup_code", fields.CupCode, Presence.Optional, 30);
        ContractRules.Text(failures, "cig_code", fields.CigCode, Presence.Optional, 30);
        ContractRules.Text(failures, "contract_number", fields.ContractNumber, Presence.Optional, 64);
        ContractRules.Text(failures, "convention_code", fields.ConventionCode, Presence.Optional, 64);
        ContractRules.Text(failures, "template_name", fields.TemplateName, Presence.Optional, 255);
        _ = ContractRules.Filled(failures, "is_template", fields.IsTemplate, Presence.RequiredWhenSent);
    }

    /// <summary>Checks that the code is free and that the references belong to the tenant.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="ownId">The project being changed, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckReferencesAsync(ICollection<ValidationFailure> failures, PflProjectFields fields, Guid? ownId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return VerifyAsync(failures, fields, ownId, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private async Task VerifyAsync(ICollection<ValidationFailure> failures, PflProjectFields fields, Guid? ownId, CancellationToken cancellationToken)
    {
        if (fields.ProjectCode.Value is { } code && await projects.AnyAsync(p => p.ProjectCode == code && p.Id != ownId, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "project_code", "The project code has already been taken.");
        }

        if (fields.CustomerId.Value is { } customer && !await contacts.AnyAsync(c => c.Id == customer, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "customer_id");
        }

        if (fields.CostCenterId.Value is { } center && !await costCenters.AnyAsync(c => c.Id == center, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "cost_center_id");
        }

        if (fields.ProjectManagerId.Value is { } manager
            && (tenants.TenantId is not { } tenantId
                || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == manager, cancellationToken).ConfigureAwait(false)))
        {
            Invalid(failures, "project_manager_id");
        }
    }
}
