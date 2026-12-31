// <copyright file="ConnectionTestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Outcome of a connection test with a translated message.
/// </summary>
/// <param name="Ok">Whether it worked.</param>
/// <param name="Message">The message.</param>
/// <param name="Details">Facts about the connection.</param>
public sealed record ConnectionTestDto(bool Ok, string Message, IReadOnlyDictionary<string, object?> Details);
