// <copyright file="HandleTeamsActivityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Processes a verified Bot Framework activity of Microsoft Teams.</summary>
/// <param name="Activity">The body.</param>
/// <param name="IpAddress">The address of the caller.</param>
/// <param name="UserAgent">The agent of the caller.</param>
public sealed record HandleTeamsActivityCommand(JsonElement Activity, string? IpAddress, string? UserAgent) : IRequest<JsonObject>;
