// <copyright file="NotificationWebhookResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The outcome of one post to a webhook.</summary>
/// <param name="Ok">Whether the server answered with a success status.</param>
/// <param name="Status">The status code, when the server answered.</param>
/// <param name="Body">The start of the answer.</param>
/// <param name="Error">What went wrong.</param>
public sealed record NotificationWebhookResultDto(bool Ok, int? Status, string? Body, string? Error);
