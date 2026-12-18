// <copyright file="ClosureFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>What the closure of a project looks at.</summary>
/// <param name="OpenTimeEntries">The hours still draft, submitted or rejected.</param>
/// <param name="PendingCosts">The costs waiting for approval.</param>
/// <param name="BillsTimeAndMaterials">Whether the contract recharges hours and costs to the customer.</param>
/// <param name="UnbilledValue">The value of the hours and costs not invoiced.</param>
/// <param name="UnbilledMilestones">The completed milestones not invoiced.</param>
/// <param name="DraftInvoices">The invoices of the project not issued.</param>
/// <param name="RecognisesRevenue">Whether the project recognises revenue.</param>
/// <param name="UnbilledRecognisedRevenue">The recognised revenue not invoiced.</param>
/// <param name="OpenCommitments">The open purchase order commitments.</param>
public sealed record ClosureFigures(
    int OpenTimeEntries,
    int PendingCosts,
    bool BillsTimeAndMaterials,
    decimal UnbilledValue,
    int UnbilledMilestones,
    int DraftInvoices,
    bool RecognisesRevenue,
    decimal UnbilledRecognisedRevenue,
    decimal OpenCommitments);
