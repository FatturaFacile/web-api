// <copyright file="GetPrivacySettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Compliance.Deadlines;

/// <summary>
/// Gets the privacy settings ("GET /api/v1/settings/privacy/settings").
/// </summary>
public sealed record GetPrivacySettingsQuery : IQuery<PrivacySettingsDto>;
