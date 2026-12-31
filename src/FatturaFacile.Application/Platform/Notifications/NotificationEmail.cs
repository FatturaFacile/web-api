// <copyright file="NotificationEmail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>A rendered e-mail.</summary>
/// <param name="Subject">The subject.</param>
/// <param name="Html">The HTML document with the company branding.</param>
/// <param name="Text">The plain text.</param>
/// <param name="SenderName">The sender name of the branding.</param>
/// <param name="SenderEmail">The sender address of the branding.</param>
public sealed record NotificationEmail(string Subject, string Html, string Text, string? SenderName, string? SenderEmail);
