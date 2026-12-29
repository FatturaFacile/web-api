// <copyright file="CreateChildcareSubsidyRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Enters a subsidy rule; it is not applied until verified.</summary>
/// <param name="Canton">The canton.</param>
/// <param name="Name">The name.</param>
/// <param name="Method">The method.</param>
/// <param name="Parameters">The parameters.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="SourceReference">The official source.</param>
public sealed record CreateChildcareSubsidyRuleCommand(
    string? Canton,
    string? Name,
    string? Method,
    JsonElement? Parameters,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    string? SourceReference) : IRequest<ChildcareSubsidyRuleDto>;
