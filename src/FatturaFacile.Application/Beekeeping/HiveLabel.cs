// <copyright file="HiveLabel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// One label of the hive QR sheet.
/// </summary>
/// <param name="Code">The hive code.</param>
/// <param name="Apiary">The apiary name.</param>
/// <param name="Qr">The QR code of the hive address.</param>
public sealed record HiveLabel(string Code, string Apiary, QrCodeMatrix Qr);
