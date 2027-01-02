// <copyright file="PortalSelfBillingDownloadsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The files a supplier can download.</summary>
/// <param name="Xml">The xml.</param>
/// <param name="Pdf">The pdf.</param>
public sealed record PortalSelfBillingDownloadsDto(bool Xml, bool Pdf);
