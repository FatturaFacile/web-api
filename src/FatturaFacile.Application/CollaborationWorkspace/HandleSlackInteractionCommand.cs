// <copyright file="HandleSlackInteractionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Processes a verified Slack interaction: card buttons and the rejection reason dialog.</summary>
/// <param name="Payload">The "payload" field of the form.</param>
/// <param name="IpAddress">The address of the caller.</param>
/// <param name="UserAgent">The agent of the caller.</param>
public sealed record HandleSlackInteractionCommand(JsonElement Payload, string? IpAddress, string? UserAgent) : IRequest<JsonObject>;
