// <copyright file="PrintComplianceBadges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The compliance badges of a template.</summary>
/// <param name="SixCertified">Whether the Swiss payment part is locked and valid.</param>
/// <param name="FatturaPaCompliant">Whether the Italian courtesy footer is locked and valid.</param>
public sealed record PrintComplianceBadges(bool SixCertified, bool FatturaPaCompliant);
