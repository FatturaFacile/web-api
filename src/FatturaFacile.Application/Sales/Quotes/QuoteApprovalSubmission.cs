// <copyright file="QuoteApprovalSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// The outcome of putting a quote up for approval (Laravel "InvoicingQuoteApprovalSubmission").
/// </summary>
/// <remarks>
/// The approval workflow engine is not ported: the approval mode is always <see cref="ManualMode"/> and the workflow
/// instance is always <see langword="null"/>, so an owner, admin or sales manager decides directly.
/// </remarks>
/// <param name="Quote">The quote, waiting for approval.</param>
/// <param name="ApprovalMode">"manual" when a manager decides (the only mode until the workflow engine is ported).</param>
/// <param name="WorkflowInstanceId">The approval workflow instance, always <see langword="null"/> until the engine is ported.</param>
public sealed record QuoteApprovalSubmission(QuoteDto Quote, string ApprovalMode, Guid? WorkflowInstanceId)
{
    /// <summary>
    /// The approval mode of a quote decided directly by a manager.
    /// </summary>
    public const string ManualMode = "manual";
}
