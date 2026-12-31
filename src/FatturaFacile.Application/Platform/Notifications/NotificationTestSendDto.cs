// <copyright file="NotificationTestSendDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The outcome of a test send.</summary>
/// <param name="Status">The state of the delivery log.</param>
/// <param name="Recipient">The recipient.</param>
public sealed record NotificationTestSendDto(string Status, string Recipient);
