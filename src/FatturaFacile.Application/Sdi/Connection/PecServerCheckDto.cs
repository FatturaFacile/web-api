// <copyright file="PecServerCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// The check of one server.
/// </summary>
/// <param name="Ok">Whether the login worked.</param>
/// <param name="Error">Why it did not.</param>
public sealed record PecServerCheckDto(bool Ok, string? Error);
