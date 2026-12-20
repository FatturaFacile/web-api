// <copyright file="ArubaWebhookResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of a call of the webhook.</summary>
/// <param name="State">The state of the call, see <see cref="Domain.ArubaEInvoicing.ArubaWebhookStates"/>.</param>
/// <param name="Duplicate">Whether the call repeats one that was processed.</param>
public sealed record ArubaWebhookResultDto(string State, bool Duplicate);
