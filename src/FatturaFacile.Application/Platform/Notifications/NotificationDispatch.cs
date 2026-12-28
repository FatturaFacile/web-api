// <copyright file="NotificationDispatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Something to tell one member.</summary>
/// <param name="UserId">The recipient.</param>
/// <param name="EventKey">The event; it selects the e-mail template.</param>
/// <param name="Category">The category of the preferences.</param>
/// <param name="Title">The title.</param>
/// <param name="Body">The short text kept in the inbox and the register.</param>
/// <param name="Url">The frontend route.</param>
public sealed record NotificationDispatch(Guid UserId, string EventKey, string Category, string Title, string Body, string? Url)
{
    /// <summary>Gets the longer text for a message sent at once; it is not stored.</summary>
    public string? Detail { get; init; }
}
