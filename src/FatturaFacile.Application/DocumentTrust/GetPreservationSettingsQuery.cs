// <copyright file="GetPreservationSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Reads the settings of the preservation archive.</summary>
public sealed record GetPreservationSettingsQuery : IQuery<PreservationSettingsDto>;
