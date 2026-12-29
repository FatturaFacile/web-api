// <copyright file="TimelineStepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A step of the delivery timeline.
/// </summary>
/// <param name="Key">accepted, delivered, failed, read or preserved.</param>
/// <param name="At">When.</param>
public sealed record TimelineStepDto(string Key, DateTime? At);
