// <copyright file="RosterComplianceException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>An assignment that breaks a blocking compliance rule; the findings travel with the problem.</summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The only constructor carries the findings of the check.")]
public sealed class RosterComplianceException : DomainException
{
    /// <summary>The problem code.</summary>
    public const string ProblemCode = "roster_compliance_violation";

    /// <summary>Initializes a new instance of the <see cref="RosterComplianceException"/> class.</summary>
    /// <param name="issues">The findings; the blocking ones refuse the assignment.</param>
    public RosterComplianceException(IReadOnlyList<RosterIssue> issues)
        : base(ProblemCode, "The shift assignment breaks a blocking compliance rule.", parameters: null)
    {
        ArgumentNullException.ThrowIfNull(issues);
        Issues = issues;
    }

    /// <summary>Gets the findings of the check.</summary>
    public IReadOnlyList<RosterIssue> Issues { get; }
}
