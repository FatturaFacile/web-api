// <copyright file="PrivacyErasureOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Privacy.Compliance.Subjects;

/// <summary>
/// The result of an erasure: the legal holds that kept part of the data and the summary of what was done.
/// </summary>
/// <param name="LegalHolds">The legal holds (a JSON array, empty when none).</param>
/// <param name="Summary">The summary (a JSON object).</param>
public sealed record PrivacyErasureOutcome(JsonElement LegalHolds, JsonElement Summary);
