// <copyright file="WebhookEventDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>An event an endpoint can subscribe to.</summary>
/// <param name="Name">The event name.</param>
/// <param name="Label">The label.</param>
/// <param name="Module">The module.</param>
/// <param name="Description">The description.</param>
/// <param name="DataSchema">The name of the schema of the payload data.</param>
/// <param name="DataFields">The fields of the payload data.</param>
public sealed record WebhookEventDefinition(
    string Name,
    string Label,
    string Module,
    string Description,
    string DataSchema,
    IReadOnlyDictionary<string, WebhookFieldDefinition> DataFields);
