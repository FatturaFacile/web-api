// <copyright file="DebtCollectionNoticeHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Dispatch;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.DebtCollection;

/// <summary>The small helpers behind the dunning notices.</summary>
public sealed class DebtCollectionNoticeHelpersTests
{
    [Fact]
    public void Fill_ReplacesThePlaceholders_AndBlanksTheUnknownOnes()
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal) { ["customer_name"] = "Rossi SA" };

        var text = TemplateResolver.Fill("Dear {{customer_name}}, pay {{amount}}.", values);

        Assert.Equal("Dear Rossi SA, pay .", text);
        Assert.Equal(string.Empty, TemplateResolver.Fill(null!, values));
        Assert.Throws<ArgumentNullException>(() => TemplateResolver.Fill("x", null!));
    }

    [Fact]
    public void Hold_CoversTheWholeCustomer_OrOnlyTheListedItems()
    {
        var customer = Guid.NewGuid();
        var item = Guid.NewGuid();
        var whole = new DunningHold(customer, [], "dispute");
        var partial = new DunningHold(customer, [item], "plan");

        Assert.True(whole.Covers(customer, item));
        Assert.True(partial.Covers(customer, item));
        Assert.False(partial.Covers(customer, Guid.NewGuid()));
        Assert.False(whole.Covers(Guid.NewGuid(), item));
    }

    [Fact]
    public void TemplateCodes_AreBuiltPerLevel()
    {
        Assert.Equal("level_0", DunningTemplateCodes.ForLevel(0));
        Assert.Equal("level_3", DunningTemplateCodes.ForLevel(3));
    }

    [Fact]
    public void Amounts_AreFormattedInvariantly_AndSwissStyle()
    {
        Assert.Equal("1234.50", NoticeComposer.FormatAmount(1234.5m));
        Assert.Equal("1'234.50", NoticePdfRenderer.Swiss(1234.5m));
    }

    [Fact]
    public void DeliveryResults_TellSuccessAndFailure()
    {
        var ok = DunningDeliveryResult.Delivered("id-1");
        var ko = DunningDeliveryResult.Failed("boom");

        Assert.True(ok.Succeeded);
        Assert.Equal("id-1", ok.MessageId);
        Assert.False(ko.Succeeded);
        Assert.Equal("boom", ko.Error);
    }

    [Fact]
    public void Package_HoldsThePdfTheMessageAndTheManifest()
    {
        var notice = new DunningNotice { Number = "DC-2025-000001", Subject = "Reminder", Body = "Please pay", Currency = "EUR" };

        var bytes = NoticePackageBuilder.Build(notice, [], [], null, [37, 80, 68, 70]);

        using var zip = new ZipArchive(new MemoryStream(bytes));
        var names = zip.Entries.Select(e => e.Name).ToList();
        Assert.Contains(names, n => n.EndsWith(".pdf", StringComparison.Ordinal));
        Assert.Contains("message.txt", names);
        Assert.Contains("manifest.json", names);
    }

    [Fact]
    public void FilterRules_ReportOnlyTheMalformedValues()
    {
        var failures = new List<ValidationFailure>();

        DebtFilterRules.Uuid(failures, "customer_id", new Optional<string?>("nope"));
        DebtFilterRules.Uuid(failures, "batch_id", new Optional<string?>(Guid.NewGuid().ToString()));
        DebtFilterRules.Whole(failures, "level", new Optional<string?>("9"), 0, 3);
        DebtFilterRules.Whole(failures, "level", new Optional<string?>("x"), 0, 3);
        DebtFilterRules.Whole(failures, "level", new Optional<string?>("2"), 0, 3);
        DebtFilterRules.Day(failures, "as_of", new Optional<string?>("2025/01/01"));
        DebtFilterRules.Day(failures, "as_of", new Optional<string?>("2025-01-01"));
        DebtFilterRules.Flag(failures, "include_excluded", new Optional<string?>("maybe"));
        DebtFilterRules.Flag(failures, "include_excluded", new Optional<string?>("true"));

        Assert.Equal(["customer_id", "level", "level", "as_of", "include_excluded"], failures.Select(f => f.PropertyName));
        Assert.True(DebtFilterRules.IsTrue("1"));
        Assert.True(DebtFilterRules.IsTrue("TRUE"));
        Assert.False(DebtFilterRules.IsTrue(null));
        Assert.False(DebtFilterRules.IsTrue("0"));
        Assert.Null(DebtFilterRules.Id("nope"));
        Assert.NotNull(DebtFilterRules.Id(Guid.NewGuid().ToString()));
        Assert.Null(DebtFilterRules.DayOf("01/01/2025"));
        Assert.Equal(new DateOnly(2025, 1, 1), DebtFilterRules.DayOf("2025-01-01"));
    }
}
