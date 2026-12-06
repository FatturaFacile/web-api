// <copyright file="UpdatePreferencesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Settings.Preferences;

/// <summary>
/// Updates one preference group of the active tenant ("PUT /api/v1/settings/preferences/{group}"). Only the options
/// the group defines are validated and kept; a null clears an option.
/// </summary>
/// <param name="Group">The preference group.</param>
/// <param name="Body">The JSON body with the options.</param>
public sealed record UpdatePreferencesCommand(string Group, JsonElement Body) : ICommand<JsonElement>, ITransactionalRequest;
