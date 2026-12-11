// <copyright file="GetReturnsSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Gets the return window and the reason codes of the company ("GET /api/v1/returns/settings").
/// </summary>
public sealed record GetReturnsSettingsQuery : IQuery<ReturnsSettingsDto>;
