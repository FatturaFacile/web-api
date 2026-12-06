// <copyright file="SrmRequisitionsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Srm;

/// <summary>
/// The requisition figures of the SRM dashboard.
/// </summary>
/// <param name="PendingApproval">The requisitions that wait for approval.</param>
/// <param name="PendingValue">The estimated value of those requisitions, with two decimals.</param>
/// <param name="ApprovedWaitingSourcing">The approved requisitions that are not sourced yet.</param>
public sealed record SrmRequisitionsDto(int PendingApproval, string PendingValue, int ApprovedWaitingSourcing);
