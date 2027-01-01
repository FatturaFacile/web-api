// <copyright file="RequisitionApprovalMail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// The mail that asks an approver for a decision, with the one-click links (Laravel "RequisitionApprovalRequestedMail").
/// </summary>
/// <param name="Recipient">The email address of the approver.</param>
/// <param name="Subject">The translated subject.</param>
/// <param name="Body">The translated text.</param>
/// <param name="ApproveUrl">The link that approves.</param>
/// <param name="RejectUrl">The link that rejects.</param>
/// <param name="ExpiresAt">When the links stop working (UTC).</param>
public sealed record RequisitionApprovalMail(string Recipient, string Subject, string Body, string ApproveUrl, string RejectUrl, DateTime ExpiresAt);
