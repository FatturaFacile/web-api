// <copyright file="GetDockSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock settings.</summary>
public sealed record GetDockSettingsQuery : IQuery<DockSettingsDto>;
