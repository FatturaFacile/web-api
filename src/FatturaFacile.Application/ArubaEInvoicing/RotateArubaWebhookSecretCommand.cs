// <copyright file="RotateArubaWebhookSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Generates a new webhook secret (owners and administrators); the old one stops working.</summary>
public sealed record RotateArubaWebhookSecretCommand : ICommand<ArubaConfigurationDto>, ITransactionalRequest;
