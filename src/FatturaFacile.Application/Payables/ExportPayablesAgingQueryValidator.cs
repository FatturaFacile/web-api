// <copyright file="ExportPayablesAgingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the filters of the payables aging export.
/// </summary>
public sealed class ExportPayablesAgingQueryValidator : PayablesAgingFilterValidator<ExportPayablesAgingQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExportPayablesAgingQueryValidator"/> class.
    /// </summary>
    public ExportPayablesAgingQueryValidator()
        : base(q => q.Filter)
    {
    }
}
