// <copyright file="TenantSelfReference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// A foreign key of a table to itself (a tree of rows): a parent row must be inserted before its children.
/// </summary>
/// <param name="Column">The column that holds the parent.</param>
/// <param name="PrincipalColumn">The column of the parent that it points to.</param>
public sealed record TenantSelfReference(string Column, string PrincipalColumn);
