// <copyright file="PrintLayoutComplianceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>Runs every compliance strategy that applies to a template.</summary>
/// <param name="strategies">The strategies.</param>
public sealed class PrintLayoutComplianceChecker(IEnumerable<IPrintLayoutComplianceStrategy> strategies)
{
    private readonly IReadOnlyList<IPrintLayoutComplianceStrategy> _strategies = [.. strategies];

    /// <summary>Gets a checker with the standard strategies.</summary>
    public static PrintLayoutComplianceChecker Standard { get; } = new([new SwissQrBillComplianceStrategy(), new ItalianCourtesyDdtComplianceStrategy()]);

    /// <summary>Gets the compliance badges of a template: SIX certified and FatturaPA compliant.</summary>
    /// <param name="context">The template.</param>
    /// <param name="violations">The violations found.</param>
    /// <returns>The badges.</returns>
    public static PrintComplianceBadges Badges(PrintComplianceContext context, IReadOnlyList<PrintLayoutViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(violations);
        var clean = !violations.Any(violation => violation.IsError);
        return new PrintComplianceBadges(
            context.Zone(PrintZoneTypes.SwissQrBill) is not null && clean,
            context.Zone(PrintZoneTypes.ItalianCourtesyFooter) is not null && clean);
    }

    /// <summary>Checks a template.</summary>
    /// <param name="context">The template.</param>
    /// <returns>The violations of the strategies that apply to it.</returns>
    public IReadOnlyList<PrintLayoutViolation> Check(PrintComplianceContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return [.. _strategies.Where(strategy => strategy.Supports(context)).SelectMany(strategy => strategy.Check(context))];
    }
}
