// <copyright file="RmaCarrierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// A carrier that can book a prepaid return label.
/// </summary>
/// <param name="Code">The carrier code.</param>
/// <param name="Name">The display name.</param>
public sealed record RmaCarrierDto(string Code, string Name);
