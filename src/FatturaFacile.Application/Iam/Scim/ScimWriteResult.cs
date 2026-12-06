// <copyright file="ScimWriteResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The outcome of a SCIM creation: the resource, or a uniqueness conflict (which is logged, so it is not an exception).
/// </summary>
/// <typeparam name="T">The resource type.</typeparam>
/// <param name="Resource">The created resource, <see langword="null"/> on conflict.</param>
/// <param name="Conflict">Whether the resource already exists.</param>
public sealed record ScimWriteResult<T>(T? Resource, bool Conflict)
    where T : class;
