// <copyright file="RibaCollectionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Riba;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.UnitTests.Treasury;

/// <summary>
/// The Ri.Ba. building blocks: bank coordinates, the CBI flat file and the receipt and payment line transitions.
/// </summary>
public sealed class RibaCollectionsTests
{
    [Fact]
    public void BankCoordinates_AreReadFromAnItalianIban()
    {
        var coordinates = RibaBankCoordinates.From("IT60X0542811101000000123456");

        Assert.NotNull(coordinates);
        Assert.Equal(("05428", "11101"), (coordinates.Abi, coordinates.Cab));
        Assert.Equal("000000123456", coordinates.Account);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("DE89370400440532013000")]
    public void BankCoordinates_AreMissing_ForAnythingButAnItalianIban(string? iban) =>
        Assert.Null(RibaBankCoordinates.From(iban));

    [Fact]
    public void FlatFile_HasFixedWidthRecords_ForEveryReceipt()
    {
        var receipt = new RibaReceipt(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 1, new DateOnly(2026, 3, 31), 122.50m);
        receipt.SetDebtor("Società Àcme & C.", "RSSMRA80A01H501U", "Via Roma 10", "20121", "Milano", "05428", "11101");
        var creditor = new RibaCreditor("Creditor Srl", "01234567890", RibaBankCoordinates.From("IT60X0542811101000000123456")!);

        var file = RibaFlatFileBuilder.Build("AB123", [new RibaFileReceipt(receipt, "INV-1", new DateOnly(2026, 2, 1))], creditor, "SUPPORT", new DateTime(2026, 2, 2, 0, 0, 0, DateTimeKind.Utc));
        var lines = file.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.True(lines.Length >= 9);
        Assert.All(lines, line => Assert.Equal(RibaFlatFileBuilder.RecordLength, line.Length));
        Assert.StartsWith(" IBAB123", lines[0], StringComparison.Ordinal);
        Assert.Contains(lines, line => line.Contains("EF", StringComparison.Ordinal));
        Assert.DoesNotContain("à", file, StringComparison.Ordinal);
    }

    [Fact]
    public void Receipt_FollowsItsLifecycle()
    {
        var receipt = new RibaReceipt(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), 2, new DateOnly(2026, 3, 31), 10m);
        Assert.Equal(RibaReceiptStatuses.Pending, receipt.Status);
        Assert.True(receipt.IsOpen);

        receipt.Present();
        Assert.Equal(RibaReceiptStatuses.Presented, receipt.Status);

        receipt.MarkPaid(Guid.NewGuid());
        Assert.Equal(RibaReceiptStatuses.Paid, receipt.Status);
        Assert.False(receipt.IsOpen);

        receipt.MarkUnpaid(new DateOnly(2026, 4, 5), "Insufficient funds", 3m);
        Assert.Equal(RibaReceiptStatuses.Unpaid, receipt.Status);
    }

    [Fact]
    public void PaymentLine_IsClearedWhenReconciled()
    {
        var line = new PaymentLine(Guid.NewGuid(), 1, "Acme", "IT60X0542811101000000123456", 10m, "EUR", "INSTR-1", "E2E-1", new DateOnly(2026, 3, 31));

        line.Clear();

        Assert.Equal(PaymentLineStatuses.Cleared, line.Status);
    }

    [Fact]
    public void Batch_RecordsTheExportOfTheFlatFile()
    {
        var batch = new PaymentBatch(Guid.NewGuid(), "PAY-1", PaymentBatchMethods.Riba, "cbi_riba", "n/a", new DateOnly(2026, 3, 31), "EUR", null);
        var at = new DateTime(2026, 3, 1, 8, 0, 0, DateTimeKind.Utc);

        batch.ExportFlatFile(new string('a', 64), at, null);

        Assert.Equal(PaymentBatchStatuses.Exported, batch.Status);
        Assert.Equal(new string('a', 64), batch.XmlSha256);
        Assert.Equal(at, batch.ExportedAt);
    }
}
