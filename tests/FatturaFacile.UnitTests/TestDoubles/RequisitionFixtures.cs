// <copyright file="RequisitionFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Seeds the requisitions of the <see cref="ProcurementHarness"/>: requisitions in any status, their lines, the roles of
/// the callers and the approval chain.
/// </summary>
public static class RequisitionFixtures
{
    public static TenantMembership AddMemberWithRole(this ProcurementHarness harness, Guid userId, string role)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var membership = new TenantMembership(harness.Tenant, userId, role);
        harness.Repository<TenantMembership>().Items.Add(membership);
        return membership;
    }

    /// <summary>
    /// Makes a new member with the role the acting user.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="role">The tenant role.</param>
    /// <returns>The identifier of the new acting user.</returns>
    public static Guid ActAs(this ProcurementHarness harness, string role)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var user = Guid.NewGuid();
        _ = harness.AddMemberWithRole(user, role);
        harness.ActingUser = user;
        return user;
    }

    /// <summary>
    /// Adds a requisition made by <paramref name="requester"/> (by default somebody else than the acting user).
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="requester">The requester.</param>
    /// <param name="status">The status, written directly.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="costCenter">The cost center of the header.</param>
    /// <param name="configure">Changes the requisition before it is stored.</param>
    /// <returns>The requisition.</returns>
    public static PurchaseRequisition AddRequisition(this ProcurementHarness harness, Guid? requester = null, string status = RequisitionStatuses.Draft, string currency = "EUR", Guid? costCenter = null, Action<PurchaseRequisition>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        var number = "PR-" + (harness.Repository<PurchaseRequisition>().Items.Count + 1).ToString("0000", System.Globalization.CultureInfo.InvariantCulture);
        var requisition = new PurchaseRequisition(number, requester ?? Guid.NewGuid());
        requisition.AssignTenant(harness.Tenant);
        requisition.StampCreated(harness.Now, by: null);
        requisition.Revise(new RequisitionHeader("Office", null, costCenter, null, "normal", new DateOnly(2026, 12, 20), null, currency, null));
        ProcurementHarness.SetProperty(requisition, nameof(PurchaseRequisition.Status), status);
        configure?.Invoke(requisition);
        harness.Repository<PurchaseRequisition>().Items.Add(requisition);
        return requisition;
    }

    /// <summary>
    /// Adds a line to a requisition and refreshes the total of the requisition.
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="requisition">The requisition.</param>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The requested quantity.</param>
    /// <param name="unitPrice">The estimated unit price.</param>
    /// <param name="configure">Changes the line before it is stored.</param>
    /// <returns>The line.</returns>
    public static PurchaseRequisitionLine AddRequisitionLine(this ProcurementHarness harness, PurchaseRequisition requisition, string description = "Chairs", decimal quantity = 10m, decimal unitPrice = 5m, Action<PurchaseRequisitionLine>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(requisition);
        var lines = harness.Repository<PurchaseRequisitionLine>();
        var line = new PurchaseRequisitionLine(requisition.Id, lines.Items.Count(l => l.PurchaseRequisitionId == requisition.Id) + 1, description, quantity);
        line.AssignTenant(harness.Tenant);
        line.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.FreeText, null, null, null, "PCS", unitPrice, decimal.Round(quantity * unitPrice, 2, MidpointRounding.AwayFromZero), null, null));
        configure?.Invoke(line);
        lines.Items.Add(line);
        requisition.SetTotal(lines.Items.Where(l => l.PurchaseRequisitionId == requisition.Id).Sum(l => l.EstimatedLineTotal));
        return line;
    }

    /// <summary>
    /// Puts a requisition under approval along the default chain of its amount (or the given tiers).
    /// </summary>
    /// <param name="harness">The harness.</param>
    /// <param name="requisition">The requisition.</param>
    /// <param name="tiers">The tiers, or <see langword="null"/> for the default chain.</param>
    public static void StartApproval(this ProcurementHarness harness, PurchaseRequisition requisition, IReadOnlyList<ApprovalTier>? tiers = null)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(requisition);
        var chain = tiers ?? RequisitionApprovalChain.Resolve(requisition.TotalEstimatedAmount);
        requisition.StartApproval(RequisitionApprovalChain.Serialize(chain), chain[0].Level, harness.Now);
    }

    public static RequisitionLineInput LineInput(string? description = "Chairs", decimal? quantity = 2m, decimal? unitPrice = 5m, Guid? catalogItem = null) =>
        new(null, catalogItem, null, null, description, quantity, "PCS", unitPrice, null, null);
}
