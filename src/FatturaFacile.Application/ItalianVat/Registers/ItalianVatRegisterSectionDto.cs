// <copyright file="ItalianVatRegisterSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// The sectional of a register view.
/// </summary>
/// <param name="Id">The sectional.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="RegisterType">The register.</param>
public sealed record ItalianVatRegisterSectionDto(Guid Id, string Code, string Name, string RegisterType);
