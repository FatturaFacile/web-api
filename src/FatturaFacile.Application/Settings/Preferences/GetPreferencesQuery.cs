// <copyright file="GetPreferencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Gets the preferences of the active tenant by group ("GET /api/v1/settings/preferences").
/// </summary>
public sealed record GetPreferencesQuery : IQuery<IReadOnlyDictionary<string, JsonElement>>;
