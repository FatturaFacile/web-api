// <copyright file="RedactedEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Playground;

/// <summary>
/// A placeholder of the redacted text.
/// </summary>
/// <param name="Token">The placeholder, for instance "[IBAN_1]".</param>
/// <param name="Type">The kind of personal data.</param>
/// <param name="Occurrences">How many times the placeholder appears in the redacted text.</param>
public sealed record RedactedEntityDto(string Token, string Type, int Occurrences);
