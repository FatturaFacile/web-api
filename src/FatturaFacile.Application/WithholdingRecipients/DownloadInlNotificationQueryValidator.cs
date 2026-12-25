// <copyright file="DownloadInlNotificationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Validates <see cref="DownloadInlNotificationQuery"/>.</summary>
public sealed class DownloadInlNotificationQueryValidator : AbstractValidator<DownloadInlNotificationQuery>
{
    private static readonly string[] Formats = ["pdf", "xml", "json"];

    /// <summary>Initializes a new instance of the <see cref="DownloadInlNotificationQueryValidator"/> class.</summary>
    public DownloadInlNotificationQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) => TaxPaymentChecks.OneOf(context, "format", query.Format, Formats));
    }
}
