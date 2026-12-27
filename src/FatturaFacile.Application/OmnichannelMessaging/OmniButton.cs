// <copyright file="OmniButton.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A quick reply or link button of a template.</summary>
/// <param name="Id">The identifier sent back by the provider.</param>
/// <param name="Type">"quick_reply" or "url".</param>
/// <param name="Label">The text.</param>
/// <param name="Url">The address of a link button.</param>
[SuppressMessage("Design", "CA1054:URI-like parameters should not be strings", Justification = "Returned as text.")]
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as text.")]
public sealed record OmniButton(string? Id, string? Type, string? Label, string? Url);
