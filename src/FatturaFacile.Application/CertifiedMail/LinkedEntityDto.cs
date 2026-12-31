// <copyright file="LinkedEntityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The record a message is linked to.
/// </summary>
/// <param name="Type">The record type.</param>
/// <param name="Id">The record.</param>
/// <param name="Label">The label.</param>
public sealed record LinkedEntityDto(string Type, Guid Id, string Label);
