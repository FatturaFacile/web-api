// <copyright file="BulkUserDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The member who started an operation.</summary>
/// <param name="Id">The id.</param>
/// <param name="Name">The name.</param>
public sealed record BulkUserDto(Guid Id, string Name);
