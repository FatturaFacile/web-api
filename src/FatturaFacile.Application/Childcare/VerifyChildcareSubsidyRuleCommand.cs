// <copyright file="VerifyChildcareSubsidyRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records that a rule was checked against its official source.</summary>
/// <param name="SourceReference">The official source.</param>
public sealed record VerifyChildcareSubsidyRuleCommand(string? SourceReference) : IRequest<ChildcareSubsidyRuleDto>
{
    /// <summary>Gets the rule, taken from the route.</summary>
    [JsonIgnore]
    public Guid RuleId { get; init; }
}
