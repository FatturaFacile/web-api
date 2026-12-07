// <copyright file="UploadIso20022FileCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Iso20022;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Banking.Iso20022;

public sealed class UploadIso20022FileCommandHandlerTests
{
    private readonly BankingHarness _harness = new();

    [Fact]
    public async Task Handle_ImportsACamtStatementAndReturnsIt()
    {
        _ = _harness.AddBank();
        var xml = BankingHarness.Camt("CH9300762011623852957", BankingHarness.Entry("CRDT", "60.00", "Payment", "R1"));

        var outcome = await Handler().Handle(new UploadIso20022FileCommand("s.xml", xml, "false"), CancellationToken.None);

        Assert.Equal(UploadIso20022FileCommandHandler.StatementType, outcome.Type);
        Assert.Null(outcome.StatusReport);
        Assert.Equal(1, outcome.Statement!.TotalEntries);
        _ = Assert.Single(_harness.Statements.Items);
    }

    [Fact]
    public async Task Handle_SummarisesAStatusReportWithoutStoringAnything()
    {
        var outcome = await Handler().Handle(new UploadIso20022FileCommand("r.xml", Pain002ReaderTests.Report), CancellationToken.None);

        Assert.Equal(UploadIso20022FileCommandHandler.StatusReportType, outcome.Type);
        Assert.Null(outcome.Statement);
        Assert.Equal(2, outcome.StatusReport!.Accepted);
        Assert.Empty(_harness.Statements.Items);
    }

    [Fact]
    public async Task Handle_RefusesACreditTransferFile()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Handler().Handle(new UploadIso20022FileCommand("p.xml", "<Document><CstmrCdtTrfInitn/></Document>"), CancellationToken.None));

        Assert.Equal(UploadIso20022FileCommandHandler.PaymentInitiationCode, error.Code);
    }

    [Fact]
    public async Task Handle_LeavesAnUnknownFileToTheStatementImporter()
    {
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Handler().Handle(new UploadIso20022FileCommand("s.xml", "CBI FLAT FILE"), CancellationToken.None));

        Assert.Equal(BankStatementImporter.UnsupportedFormatCode, error.Code);
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private UploadIso20022FileCommandHandler Handler() => new(_harness.Importer, _harness.Assembler);
}
