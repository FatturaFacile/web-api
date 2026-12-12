// <copyright file="UploadEffectScanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FluentValidation;

namespace FatturaFacile.Application.BillsPortfolio.Attachments;

/// <summary>The rules of <see cref="UploadEffectScanCommand"/> (Laravel "UploadScanRequest").</summary>
public sealed class UploadEffectScanCommandValidator : AbstractValidator<UploadEffectScanCommand>
{
    /// <summary>The largest scan, in bytes (10240 kilobytes).</summary>
    public const int MaxBytes = 10240 * 1024;

    private static readonly string[] Sides = [PortfolioEffectAttachment.Front, PortfolioEffectAttachment.Back];

    /// <summary>
    /// Initializes a new instance of the <see cref="UploadEffectScanCommandValidator"/> class.
    /// </summary>
    public UploadEffectScanCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "side", command.Side, Presence.Required, Sides);
            if (command.Scan is not { } scan || scan.Content.IsEmpty)
            {
                ContractRules.Add(failures, "scan", "The scan field is required.");
            }
            else if (ScanTypes.MimeTypeOf(scan.FileName) is null)
            {
                ContractRules.Add(failures, "scan", "The scan field must be a file of type: pdf, png, jpg, jpeg.");
            }
            else if (scan.Content.Length > MaxBytes)
            {
                ContractRules.Add(failures, "scan", "The scan field must not be greater than 10240 kilobytes.");
            }
        });
    }
}
