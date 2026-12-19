// <copyright file="PayrollCertificatesGeneratedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of the generation of the salary certificates of a year.</summary>
/// <param name="Generated">The number of certificates generated.</param>
public sealed record PayrollCertificatesGeneratedDto(int Generated);
