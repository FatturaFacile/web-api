// <copyright file="RotateOaiWebhookSecretCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Issues a new webhook secret, returned once; the callbacks must be bound again.</summary>
/// <param name="RequestBaseUrl">The address under which the API was reached.</param>
public sealed record RotateOaiWebhookSecretCommand(string RequestBaseUrl) : IRequest<OaiSettingDto>;
