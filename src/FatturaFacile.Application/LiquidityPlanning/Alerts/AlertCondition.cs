// <copyright file="AlertCondition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;

namespace FatturaFacile.Application.LiquidityPlanning.Alerts;

/// <summary>An early-warning condition that holds now: one condition is one alert.</summary>
/// <param name="Type">The type of condition.</param>
/// <param name="Key">The key that tells two conditions of the same type apart.</param>
/// <param name="Severity">The severity.</param>
/// <param name="TitleKey">The translation key of the title.</param>
/// <param name="MessageKey">The translation key of the message.</param>
/// <param name="Params">The values that fill the message.</param>
public sealed record AlertCondition(string Type, string Key, string Severity, string TitleKey, string MessageKey, IReadOnlyDictionary<string, string> Params)
{
    /// <summary>Gets the fingerprint that identifies the alert of the condition: the SHA-256 of the type and the key.</summary>
    public string Fingerprint => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(Type + "|" + Key)));
}
