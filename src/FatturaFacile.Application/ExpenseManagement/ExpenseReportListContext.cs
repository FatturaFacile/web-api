// <copyright file="ExpenseReportListContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>What the rows of a page of expense reports need besides the reports themselves.</summary>
/// <param name="Viewer">Who looks at the reports.</param>
/// <param name="Names">The names of the owners.</param>
/// <param name="Violations">The lines with a violation and with a blocking violation of each report.</param>
public sealed record ExpenseReportListContext(
    ExpenseViewer Viewer,
    IReadOnlyDictionary<Guid, string> Names,
    IReadOnlyDictionary<Guid, (int Total, int Blocking)> Violations);
