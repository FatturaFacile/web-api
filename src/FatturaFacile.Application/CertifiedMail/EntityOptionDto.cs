// <copyright file="EntityOptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A record of the entity picker.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="Label">The label.</param>
public sealed record EntityOptionDto(Guid Id, string Label);
