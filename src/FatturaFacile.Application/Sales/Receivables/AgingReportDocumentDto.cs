// <copyright file="AgingReportDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An open installment of the receivables aging report.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="InvoiceNumber">The invoice number.</param>
/// <param name="Installment">The installment.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OpenAmount">The open amount.</param>
/// <param name="DaysPastDue">The days past the due date.</param>
/// <param name="Bucket">The aging bucket.</param>
public sealed record AgingReportDocumentDto(
    Guid InvoiceId,
    string InvoiceNumber,
    int Installment,
    DateOnly? DueDate,
    [property: FixedScaleDecimal(2)] decimal OpenAmount,
    int DaysPastDue,
    string Bucket);
