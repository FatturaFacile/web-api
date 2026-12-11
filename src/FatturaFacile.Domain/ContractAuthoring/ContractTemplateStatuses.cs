// <copyright file="ContractTemplateStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// The states of a contract template (Laravel "ContractTemplate::Statuses").
/// </summary>
public static class ContractTemplateStatuses
{
    /// <summary>The template is being prepared and cannot be assembled.</summary>
    public const string Draft = "draft";

    /// <summary>The template can be assembled into a contract text.</summary>
    public const string Active = "active";

    /// <summary>The template is kept for the record and cannot be assembled.</summary>
    public const string Archived = "archived";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, Archived];
}
