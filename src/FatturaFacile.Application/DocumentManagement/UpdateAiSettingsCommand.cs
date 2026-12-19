// <copyright file="UpdateAiSettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Allows or forbids the external AI providers for the company (owners and administrators).</summary>
/// <param name="ExternalProvidersEnabled">True to allow hosted providers.</param>
public sealed record UpdateAiSettingsCommand(bool? ExternalProvidersEnabled) : ICommand<DmsAiSettingsDto>, ITransactionalRequest;
