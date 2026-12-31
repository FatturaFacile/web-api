// <copyright file="ConnectionCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Details of a successful connection test.
/// </summary>
/// <param name="Details">Facts about the connection.</param>
public sealed record ConnectionCheck(IReadOnlyDictionary<string, object?> Details);
