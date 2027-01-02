// <copyright file="CommitRegistryImportPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of an import confirmation.</summary>
/// <param name="OnDuplicate">Skip or update.</param>
public sealed record CommitRegistryImportPayload(string? OnDuplicate);
