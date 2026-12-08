// <copyright file="SwissQrCodeEncoder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using QRCoder;

namespace FatturaFacile.Infrastructure.SwissFiscal;

/// <summary>
/// Encodes the Swiss QR code with QRCoder (UTF-8, error correction level M), without the quiet zone.
/// </summary>
public sealed class SwissQrCodeEncoder : IQrCodeEncoder
{
    /// <inheritdoc/>
    public QrCodeMatrix Encode(string payload)
    {
        ArgumentException.ThrowIfNullOrEmpty(payload);
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.M, forceUtf8: true);
        var matrix = data.ModuleMatrix;
        var size = 21 + (4 * (data.Version - 1));
        var quietZone = (matrix.Count - size) / 2;
        var modules = new QrCodeMatrix(size);
        for (var row = 0; row < size; row++)
        {
            for (var column = 0; column < size; column++)
            {
                modules.Set(row, column, matrix[row + quietZone][column + quietZone]);
            }
        }

        return modules;
    }
}
