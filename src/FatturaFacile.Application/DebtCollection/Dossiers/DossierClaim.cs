// <copyright file="DossierClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>One invoice of the claim of an enforcement request.</summary>
/// <param name="ReceivableItemId">The open item.</param>
/// <param name="InvoiceId">The invoice, if the item has one.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="IssueDate">The issue date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Principal">The amount still open.</param>
/// <param name="OriginalAmount">The amount of the invoice.</param>
/// <param name="Interest">The default interest up to the day of the dossier.</param>
/// <param name="InterestDays">The days of delay the interest covers.</param>
/// <param name="RatePercent">The annual rate in percent.</param>
/// <param name="Settlements">The payments and credits received so far.</param>
public sealed record DossierClaim(
    Guid ReceivableItemId,
    Guid? InvoiceId,
    string DocumentNumber,
    DateOnly IssueDate,
    DateOnly DueDate,
    decimal Principal,
    decimal OriginalAmount,
    decimal Interest,
    int InterestDays,
    decimal RatePercent,
    IReadOnlyList<DossierSettlement> Settlements);
