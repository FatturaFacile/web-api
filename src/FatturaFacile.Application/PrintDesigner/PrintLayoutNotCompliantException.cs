// <copyright file="PrintLayoutNotCompliantException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Raised when a template breaks a layout or regulatory rule (HTTP 422); it carries the violations.</summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The only constructor carries the violations.")]
public sealed class PrintLayoutNotCompliantException : DomainException
{
    /// <summary>The code of the problem.</summary>
    public const string ProblemCode = "layout_not_compliant";

    /// <summary>Initializes a new instance of the <see cref="PrintLayoutNotCompliantException"/> class.</summary>
    /// <param name="violations">The blocking violations.</param>
    public PrintLayoutNotCompliantException(IReadOnlyList<PrintViolationDto> violations)
        : base(ProblemCode, "The layout does not satisfy the layout or regulatory rules.", parameters: null)
    {
        ArgumentNullException.ThrowIfNull(violations);
        Violations = violations;
    }

    /// <summary>Gets the blocking violations.</summary>
    public IReadOnlyList<PrintViolationDto> Violations { get; }
}
