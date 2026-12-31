// <copyright file="AdrDriverCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The outcome of the check of the driver.</summary>
/// <param name="Checked">Whether the check applies.</param>
/// <param name="Valid">Whether it passed.</param>
/// <param name="CertificateId">The certificate.</param>
public sealed record AdrDriverCheckDto(bool Checked, bool? Valid, Guid? CertificateId);
