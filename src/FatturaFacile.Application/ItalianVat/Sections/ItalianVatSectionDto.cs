// <copyright file="ItalianVatSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Sections;

/// <summary>
/// A sectional as the API shows it (Laravel "VatSectionResource").
/// </summary>
/// <param name="Id">The sectional.</param>
/// <param name="RegisterType">The register.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="DocumentKind">The default document kind.</param>
/// <param name="IsActive">Whether lines can be recorded.</param>
public sealed record ItalianVatSectionDto(Guid Id, string RegisterType, string Code, string Name, string? DocumentKind, bool IsActive);
