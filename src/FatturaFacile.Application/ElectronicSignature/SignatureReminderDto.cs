// <copyright file="SignatureReminderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>The outcome of a reminder.</summary>
/// <param name="Reminded">The recipients who were reminded.</param>
public sealed record SignatureReminderDto(int Reminded);
