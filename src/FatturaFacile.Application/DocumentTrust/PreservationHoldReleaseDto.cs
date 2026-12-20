// <copyright file="PreservationHoldReleaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The outcome of releasing the legal hold of a package.</summary>
/// <param name="Released">True when a hold was in force and was released.</param>
public sealed record PreservationHoldReleaseDto(bool Released);
