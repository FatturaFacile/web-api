// <copyright file="CreateCrmLeadWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates a web-to-lead address with its secret.</summary>
public sealed record CreateCrmLeadWebhookCommand : ICommand<CrmLeadWebhookDto>
{
    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the provider.</summary>
    public string? Provider { get; init; }

    /// <summary>Gets the source of the captured leads.</summary>
    public Guid? LeadSourceId { get; init; }

    /// <summary>Gets the treatment of duplicates.</summary>
    public string? DuplicateStrategy { get; init; }

    /// <summary>Gets the field mapping.</summary>
    public IReadOnlyDictionary<string, string>? FieldMap { get; init; }
}
