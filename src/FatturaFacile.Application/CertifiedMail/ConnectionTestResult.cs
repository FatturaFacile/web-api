// <copyright file="ConnectionTestResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Outcome of a connection test; the message key is translated by the host.
/// </summary>
/// <param name="Ok">Whether it worked.</param>
/// <param name="MessageKey">connection_ok or an error key.</param>
/// <param name="Details">Facts about the connection.</param>
public sealed record ConnectionTestResult(bool Ok, string MessageKey, IReadOnlyDictionary<string, object?> Details);
