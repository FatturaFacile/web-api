// <copyright file="RecipientAlertsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.WithholdingRecipients;

namespace FatturaFacile.UnitTests.WithholdingRecipients;

/// <summary>Tests of the compliance alerts of a recipient.</summary>
public sealed class RecipientAlertsTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    /// <summary>An agent is alerted on a missing or expiring declaration and on a missing mandate.</summary>
    /// <param name="daysLeft">The days until the declaration ends; null when there is none.</param>
    /// <param name="expected">The first alert.</param>
    [Theory]
    [InlineData(null, "agent_certificate_missing")]
    [InlineData(-1, "agent_certificate_missing")]
    [InlineData(60, "agent_certificate_expiring")]
    [InlineData(61, "enasarco_mandate_missing")]
    public void Agent_IsAlerted(int? daysLeft, string expected)
    {
        DateOnly? end = daysLeft is { } days ? Today.AddDays(days) : null;

        var alerts = Of(new RecipientProfile { Regime = RecipientRegimes.Agent25Bis }, 0m, end);

        Assert.Equal(expected, alerts[0]);
        Assert.Contains("enasarco_mandate_missing", alerts);
    }

    /// <summary>A royalty author without birth date or readable tax code is alerted.</summary>
    [Fact]
    public void Author_NeedsABirthDate()
    {
        var unknown = Of(new RecipientProfile { Regime = RecipientRegimes.AuthorRoyalty }, 0m);
        var coded = Of(new RecipientProfile { Regime = RecipientRegimes.AuthorRoyalty, TaxCode = "RSSMRA85T10A562S" }, 0m);

        Assert.Equal(["birth_date_missing"], unknown);
        Assert.Empty(coded);
    }

    /// <summary>Thresholds are exceeded only above the limit, third party income of the year included.</summary>
    [Fact]
    public void Thresholds_AreExceededAboveTheLimit()
    {
        var sport = new RecipientProfile { Regime = RecipientRegimes.AmateurSports, ThirdPartyIncomeYear = 2026, ThirdPartyYtdIncome = 1m };
        var occasional = new RecipientProfile { Regime = RecipientRegimes.OccasionalWorker };
        var swiss = new RecipientProfile { Regime = RecipientRegimes.SwissDeMinimis };
        var cultural = new RecipientProfile { Regime = RecipientRegimes.SwissForeignArtist, IsCulturalSector = true };

        Assert.Empty(Of(sport, 4999m));
        Assert.Equal(["sports_threshold_reached"], Of(sport, 5000m));
        Assert.Equal(["inl_notification_missing", "occasional_threshold_reached"], Of(occasional, 5001m));
        Assert.Equal(["avs_de_minimis_exceeded"], Of(swiss, 2301m));
        Assert.Empty(Of(cultural, 2301m));
    }

    /// <summary>A communication sent in time covers today; a late one does not.</summary>
    [Fact]
    public void Occasional_IsCoveredByACommunicationSentInTime()
    {
        var worker = new RecipientProfile { Regime = RecipientRegimes.OccasionalWorker };
        var notification = new OccasionalInlNotification
        {
            WorkStartDate = Today,
            WorkEndDate = Today.AddDays(1),
            SentAt = Today.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
        };

        var covered = RecipientAlerts.Of(worker, 2026, Today, 0m, null, [notification]);
        notification.SentAt = notification.SentAt.Value.AddDays(1);
        var late = RecipientAlerts.Of(worker, 2026, Today, 0m, null, [notification]);

        Assert.Empty(covered);
        Assert.Equal(["inl_notification_missing"], late);
    }

    private static IReadOnlyList<string> Of(RecipientProfile profile, decimal gross, DateOnly? certificateEnd = null) =>
        RecipientAlerts.Of(profile, 2026, Today, gross, certificateEnd, []);
}
