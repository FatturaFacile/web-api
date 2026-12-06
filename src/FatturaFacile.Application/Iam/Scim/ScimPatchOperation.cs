// <copyright file="ScimPatchOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// One operation of a SCIM PATCH request.
/// </summary>
/// <param name="Op">The operation: add, replace or remove (case-insensitive).</param>
/// <param name="Path">The attribute path, or <see langword="null"/> when the value is an object of attributes.</param>
/// <param name="Value">The value.</param>
public sealed record ScimPatchOperation(string? Op, string? Path, JsonElement? Value);
