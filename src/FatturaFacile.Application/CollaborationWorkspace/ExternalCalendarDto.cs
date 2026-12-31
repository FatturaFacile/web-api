// <copyright file="ExternalCalendarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A calendar of the linked account.</summary>
/// <param name="Id">The identifier at the provider.</param>
/// <param name="Name">The name.</param>
public sealed record ExternalCalendarDto(string Id, string Name);
