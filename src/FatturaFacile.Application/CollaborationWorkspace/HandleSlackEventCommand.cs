// <copyright file="HandleSlackEventCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Processes a verified callback of the Slack Events API.</summary>
/// <param name="Payload">The body.</param>
public sealed record HandleSlackEventCommand(JsonElement Payload) : IRequest<JsonObject>;
