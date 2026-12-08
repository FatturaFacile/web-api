// <copyright file="SdiTransmissionClaim.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// An invoice taken for a transmission.
/// </summary>
/// <param name="Metadata">The tracked SDI state.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Xml">The file.</param>
public sealed record SdiTransmissionClaim(SdiInvoiceMetadata Metadata, string FileName, string Xml);
