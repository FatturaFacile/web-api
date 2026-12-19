// <copyright file="IPrintLayoutComplianceStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>A regulatory rule set a layout must satisfy before it is stored (Swiss SIX QR-bill style guide, Italian courtesy copy and DDT).</summary>
public interface IPrintLayoutComplianceStrategy
{
    /// <summary>Gets the stable name of the strategy.</summary>
    public string Name { get; }

    /// <summary>Tells whether the rule set applies to the template.</summary>
    /// <param name="context">The template.</param>
    /// <returns><see langword="true"/> when the zones or the document type of the template are covered.</returns>
    public bool Supports(PrintComplianceContext context);

    /// <summary>Checks a template.</summary>
    /// <param name="context">The template.</param>
    /// <returns>The violations.</returns>
    public IReadOnlyList<PrintLayoutViolation> Check(PrintComplianceContext context);
}
