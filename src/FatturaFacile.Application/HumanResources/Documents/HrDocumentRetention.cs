// <copyright file="HrDocumentRetention.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>The statutory retention of contracts and payslips: ten years from the end of the year of issue.</summary>
public static class HrDocumentRetention
{
    private const int Years = 10;

    /// <summary>Gets the last day of the statutory period.</summary>
    /// <param name="documentType">The kind of document.</param>
    /// <param name="recordDate">The day of issue, or the day of the upload when the document has none.</param>
    /// <returns>The day, or <see langword="null"/> when the kind has no statutory period.</returns>
    public static DateOnly? StatutoryEnd(string? documentType, DateOnly recordDate) =>
        documentType is not null && EmployeeDocumentTypes.Statutory.Contains(documentType, StringComparer.Ordinal)
            ? new DateOnly(Math.Min(recordDate.Year + Years, DateOnly.MaxValue.Year), 12, 31)
            : null;
}
