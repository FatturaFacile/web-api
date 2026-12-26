// <copyright file="WebhookFieldDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>A field of the data of an event payload.</summary>
/// <param name="Type">The JSON type.</param>
/// <param name="Nullable">Whether it can be null.</param>
/// <param name="Description">The description.</param>
/// <param name="Source">The key of the ERP event that provides it; not part of the answer.</param>
public sealed record WebhookFieldDefinition(
    string Type,
    bool Nullable,
    string Description,
    [property: System.Text.Json.Serialization.JsonIgnore] string Source);
