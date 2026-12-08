// <copyright file="SdiPreflightDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Xml;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The outcome of the pre-flight.
/// </summary>
/// <param name="Xml">The file that was checked.</param>
/// <param name="Valid">Whether there is no blocking finding.</param>
/// <param name="Errors">The blocking findings.</param>
/// <param name="Warnings">The other findings.</param>
public sealed record SdiPreflightDto(string Xml, bool Valid, IReadOnlyList<SdiValidationIssue> Errors, IReadOnlyList<SdiValidationIssue> Warnings);
