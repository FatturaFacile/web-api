// <copyright file="EbillPayloadFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The stored payload of a transmission, for the audit download.
/// </summary>
/// <param name="FileName">The file name.</param>
/// <param name="Xml">The XML.</param>
/// <param name="Sha256">The SHA-256 stored with it.</param>
public sealed record EbillPayloadFile(string FileName, string Xml, string Sha256);
