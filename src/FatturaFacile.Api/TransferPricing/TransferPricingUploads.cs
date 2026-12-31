// <copyright file="TransferPricingUploads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TransferPricing;

namespace FatturaFacile.Api.TransferPricing;

/// <summary>Reads the multipart uploads of the module.</summary>
public static class TransferPricingUploads
{
    /// <summary>Reads an uploaded contract; only one byte more than the largest accepted size is held, so an oversized file fails the size rule.</summary>
    /// <param name="file">The uploaded file, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when none was sent.</returns>
    public static async Task<AgreementContractFile?> ReadAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        var buffer = new byte[(int)Math.Min(file.Length, (AgreementContractRules.MaxKilobytes * 1024L) + 1L)];
        var stream = file.OpenReadStream();
        await using (stream.ConfigureAwait(false))
        {
            await stream.ReadExactlyAsync(buffer, cancellationToken).ConfigureAwait(false);
        }

        return new AgreementContractFile(file.FileName, file.ContentType, buffer);
    }
}
