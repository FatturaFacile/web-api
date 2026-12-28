// <copyright file="WordingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A title and a body.</summary>
/// <param name="Title">The title.</param>
/// <param name="Body">The body.</param>
public sealed record WordingDto(string Title, string Body);
