// <copyright file="CreateWebhookEndpointCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Creates an endpoint.</summary>
/// <param name="Name">The name.</param>
/// <param name="Url">The https URL.</param>
/// <param name="Description">The description.</param>
/// <param name="Events">The events.</param>
/// <param name="PayloadVersion">The payload version.</param>
[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "Validated as written.")]
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Validated as written.")]
public sealed record CreateWebhookEndpointCommand(string? Name, string? Url, string? Description, IReadOnlyList<string>? Events, string? PayloadVersion)
    : ICommand<WebhookEndpointDto>, ITransactionalRequest;
