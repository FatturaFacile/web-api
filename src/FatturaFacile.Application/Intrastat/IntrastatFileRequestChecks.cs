// <copyright file="IntrastatFileRequestChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Intrastat;
using FluentValidation;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The rules of <see cref="IntrastatFileRequest"/>, shared by the export and the transmission.</summary>
public static class IntrastatFileRequestChecks
{
    private const int SenderMax = 16;
    private const int SiteProgressiveMax = 999;

    /// <summary>Checks the request.</summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="request">The request.</param>
    /// <param name="channelField">The name of the channel in the body: "channel" or "file_channel".</param>
    public static void Check<T>(ValidationContext<T> context, IntrastatFileRequest request, string channelField)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(channelField);
        IntrastatChecks.OneOf(context, channelField, request.Channel, IntrastatFileChannels.All, required: true, creating: true);
        var customs = string.Equals(request.Channel.Value, IntrastatFileChannels.Customs, StringComparison.Ordinal);
        if (customs && (!request.UserCode.HasValue || request.UserCode.Value is null))
        {
            context.AddFailure("user_code", string.Create(CultureInfo.InvariantCulture, $"The user code field is required when {channelField.Replace('_', ' ')} is customs."));
        }
        else
        {
            IntrastatChecks.Pattern(context, "user_code", request.UserCode, IntrastatPatterns.FourAlphanumeric);
        }

        if (!request.CustomsSectionCode.HasValue || request.CustomsSectionCode.Value is null)
        {
            context.AddFailure("customs_section_code", "The customs section code field is required.");
        }
        else
        {
            IntrastatChecks.Pattern(context, "customs_section_code", request.CustomsSectionCode, IntrastatPatterns.UpToSixDigits);
        }

        IntrastatChecks.Text(context, "sender_code", request.SenderCode, SenderMax);
        IntrastatChecks.Pattern(context, "sender_code", request.SenderCode, IntrastatPatterns.Alphanumeric);
        if (customs && (!request.SiteProgressive.HasValue || request.SiteProgressive.Value is null))
        {
            context.AddFailure("site_progressive", string.Create(CultureInfo.InvariantCulture, $"The site progressive field is required when {channelField.Replace('_', ' ')} is customs."));
        }
        else
        {
            IntrastatChecks.Number(context, "site_progressive", request.SiteProgressive, 1, SiteProgressiveMax);
        }

        IntrastatChecks.Pattern(context, "sequence", request.Sequence, IntrastatPatterns.TwoAlphanumeric);
    }
}
