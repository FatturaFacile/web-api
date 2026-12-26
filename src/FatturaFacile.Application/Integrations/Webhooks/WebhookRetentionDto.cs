// <copyright file="WebhookRetentionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The days the delivery log is kept.</summary>
/// <param name="SucceededDays">Successful deliveries.</param>
/// <param name="DeadDays">Dead letters.</param>
/// <param name="TestDays">Test pings.</param>
public sealed record WebhookRetentionDto(int SucceededDays, int DeadDays, int TestDays);
