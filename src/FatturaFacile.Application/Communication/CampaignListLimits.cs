// <copyright file="CampaignListLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The limits of a recipient list.</summary>
public static class CampaignListLimits
{
    /// <summary>The longest pasted or uploaded text.</summary>
    public const int MaxTextLength = 500_000;

    /// <summary>The most rows of recipients; a campaign is sent within one request.</summary>
    public const int MaxRecipients = 1000;

    /// <summary>The most merge fields.</summary>
    public const int MaxColumns = 30;

    /// <summary>The longest name of a merge field.</summary>
    public const int MaxNameLength = 64;

    /// <summary>The longest value of a merge field.</summary>
    public const int MaxValueLength = CommunicationText.MaxValueLength;

    /// <summary>The rows returned as a sample.</summary>
    public const int SampleSize = 20;

    /// <summary>The refused rows reported one by one.</summary>
    public const int MaxReportedIssues = 100;
}
