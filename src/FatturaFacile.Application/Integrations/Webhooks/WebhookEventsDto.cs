// <copyright file="WebhookEventsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The catalogue of events with the retention and the signature scheme.</summary>
/// <param name="Retention">The days the delivery log is kept.</param>
/// <param name="PayloadVersions">The payload versions.</param>
/// <param name="DefaultPayloadVersion">The default version.</param>
/// <param name="Signature">How payloads are signed.</param>
/// <param name="Events">The events.</param>
public sealed record WebhookEventsDto(
    WebhookRetentionDto Retention,
    IReadOnlyList<string> PayloadVersions,
    string DefaultPayloadVersion,
    WebhookSignatureDto Signature,
    IReadOnlyList<WebhookEventDefinition> Events);
