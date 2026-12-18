// <copyright file="LifecycleReferenceLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation.Results;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>
/// Checks that the identifiers of the lifecycle forms belong to the company (Laravel "tenantOwns", "tenantMember" and "tenantExists"
/// rules): a record of another company reads as an invalid selection. A project must be a project of the
/// company.
/// </summary>
/// <param name="locations">The locations.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="passiveInvoices">The supplier invoices.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="projects">The projects.</param>
/// <param name="tenants">The active tenant.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one lookup, injected.")]
public sealed class LifecycleReferenceLookups(
    IRepository<AssetLocation> locations,
    IRepository<TenantMembership> memberships,
    IRepository<CostCenter> costCenters,
    IRepository<Contact> contacts,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<Invoice> invoices,
    IProjectLookup projects,
    ITenantProvider tenants)
{
    /// <summary>Checks the references of a transfer.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, TransferAssetCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckTransferAsync(failures, command, cancellationToken);
    }

    /// <summary>Checks the references of an improvement.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, ImproveAssetCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        return CheckImprovementAsync(failures, command, cancellationToken);
    }

    /// <summary>Checks the references of a disposal or of its preview.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The disposal fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, DisposalFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        return CheckDisposalAsync(failures, fields, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private async Task CheckTransferAsync(ICollection<ValidationFailure> failures, TransferAssetCommand command, CancellationToken cancellationToken)
    {
        if (command.ToLocationId.Value is { } location && !await locations.AnyAsync(l => l.Id == location, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "to_location_id");
        }

        if (command.ToCustodianId.Value is { } user && !(tenants.TenantId is { } tenantId && await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == user, cancellationToken).ConfigureAwait(false)))
        {
            Invalid(failures, "to_custodian_id");
        }

        if (command.ToProjectId.Value is { } project && !await projects.ExistsAsync(project, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "to_project_id");
        }

        if (command.ToCostCenterId.Value is { } costCenter && !await costCenters.AnyAsync(c => c.Id == costCenter, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "to_cost_center_id");
        }
    }

    private async Task CheckImprovementAsync(ICollection<ValidationFailure> failures, ImproveAssetCommand command, CancellationToken cancellationToken)
    {
        if (command.SupplierId.Value is { } supplier && !await contacts.AnyAsync(c => c.Id == supplier, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "supplier_id");
        }

        if (command.PurchaseInvoiceId.Value is { } invoice && !await passiveInvoices.AnyAsync(i => i.Id == invoice, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "purchase_invoice_id");
        }
    }

    private async Task CheckDisposalAsync(ICollection<ValidationFailure> failures, DisposalFields fields, CancellationToken cancellationToken)
    {
        if (fields.BuyerContactId.Value is { } buyer && !await contacts.AnyAsync(c => c.Id == buyer, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "buyer_contact_id");
        }

        if (fields.SalesInvoiceId.Value is { } invoice && !await invoices.AnyAsync(i => i.Id == invoice, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "sales_invoice_id");
        }
    }
}
