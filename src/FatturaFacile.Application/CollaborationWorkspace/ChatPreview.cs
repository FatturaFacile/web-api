// <copyright file="ChatPreview.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The preview of an ERP link shared in a chat.</summary>
/// <param name="Title">The record.</param>
/// <param name="Text">What it is worth, when known.</param>
/// <param name="Url">The link.</param>
public sealed record ChatPreview(string Title, string Text, string Url);
