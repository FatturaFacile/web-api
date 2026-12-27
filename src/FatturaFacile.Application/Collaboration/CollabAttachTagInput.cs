// <copyright file="CollabAttachTagInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>The tag to attach: an existing one by identifier, or one by name that is created when missing.</summary>
/// <param name="TagId">The tag; it wins over the name.</param>
/// <param name="Name">The name of the tag.</param>
public sealed record CollabAttachTagInput(Guid? TagId = null, string? Name = null);
