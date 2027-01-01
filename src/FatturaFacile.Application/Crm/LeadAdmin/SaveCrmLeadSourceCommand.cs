// <copyright file="SaveCrmLeadSourceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Creates a lead source (with its credentials) or changes one.</summary>
public sealed record SaveCrmLeadSourceCommand : ICommand<CrmLeadSourceDetailDto>
{
    /// <summary>Gets the source, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets a value indicating whether deliveries are accepted.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the allowed origins.</summary>
    public Optional<List<string>?> AllowedOrigins { get; init; }

    /// <summary>Gets the field mapping.</summary>
    public Optional<Dictionary<string, string>?> FieldMapping { get; init; }

    /// <summary>Gets the default product line.</summary>
    public Optional<string?> DefaultProductLine { get; init; }
}
