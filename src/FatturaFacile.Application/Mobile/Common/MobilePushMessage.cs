// <copyright file="MobilePushMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// A push message for the mobile app.
/// </summary>
/// <param name="Title">The title; empty for a silent message.</param>
/// <param name="Body">The text; empty for a silent message.</param>
/// <param name="Data">The custom key and value payload.</param>
/// <param name="Silent">Whether the message wakes the app without showing a notification.</param>
/// <param name="Category">The category of the interactive actions, when the notification has some.</param>
public sealed record MobilePushMessage(string Title, string Body, IReadOnlyDictionary<string, string> Data, bool Silent = false, string? Category = null);
