// <copyright file="PayslipDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// A document of the employee drawer (Laravel "PayslipDocument" model: the file path and the read address are hidden).
/// </summary>
/// <param name="Id">The document.</param>
/// <param name="TenantId">The company.</param>
/// <param name="UserId">The employee.</param>
/// <param name="DocumentType">The kind of the document.</param>
/// <param name="PeriodYear">The year of the period.</param>
/// <param name="PeriodMonth">The month of the period.</param>
/// <param name="Title">The title.</param>
/// <param name="Country">The country of the document.</param>
/// <param name="PublishedAt">When the document was published.</param>
/// <param name="ReadAt">When the employee first opened the document.</param>
/// <param name="ReadDeviceId">The device the document was first opened on.</param>
/// <param name="CreatedAt">When the document was created.</param>
/// <param name="UpdatedAt">When the document was last changed.</param>
public sealed record PayslipDocumentDto(
    Guid Id,
    Guid? TenantId,
    Guid UserId,
    string DocumentType,
    int PeriodYear,
    int? PeriodMonth,
    string Title,
    string? Country,
    DateTime? PublishedAt,
    DateTime? ReadAt,
    string? ReadDeviceId,
    DateTime? CreatedAt,
    DateTime? UpdatedAt)
{
    /// <summary>Builds the answer from a document.</summary>
    /// <param name="document">The document.</param>
    /// <returns>The answer.</returns>
    public static PayslipDocumentDto From(PayslipDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);
        return new PayslipDocumentDto(
            document.Id,
            document.TenantId,
            document.UserId,
            document.DocumentType,
            document.PeriodYear,
            document.PeriodMonth,
            document.Title,
            document.Country,
            document.PublishedAt,
            document.ReadAt,
            document.ReadDeviceId,
            document.CreatedAt,
            document.UpdatedAt);
    }
}
