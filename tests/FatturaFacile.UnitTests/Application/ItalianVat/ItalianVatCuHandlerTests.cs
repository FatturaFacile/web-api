// <copyright file="ItalianVatCuHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Cu;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

/// <summary>
/// Tests of the Certificazione Unica handlers and telematic file.
/// </summary>
public sealed class ItalianVatCuHandlerTests
{
    private readonly ItalianTaxHarness _harness = new();

    private BuildItalianVatCuCommandHandler Build =>
        new(_harness.Lines, _harness.Contacts, _harness.Certifications, _harness.CuReader, _harness.UnitOfWork.Object);

    private IssueItalianVatCuCommandHandler Issue =>
        new(_harness.Certifications, _harness.CuReader, _harness.Clock.Object, _harness.UnitOfWork.Object);

    [Fact]
    public async Task Build_GroupsTheRegisterAndKeepsIssuedCertifications()
    {
        var person = _harness.AddPerson();
        var payment = Guid.CreateVersion7();
        _harness.AddLine(person.Id, payment, "RT01", 200m);
        _harness.AddLine(person.Id, payment, "RT03", 40m);

        var first = Assert.Single(await Build.Handle(new(2025), CancellationToken.None));
        var again = Assert.Single(await Build.Handle(new(2025), CancellationToken.None));

        Assert.Equal(("Rossi Mario", "RSSMRA80A01H501U", "00000000000", "natural", "A"), (first.RecipientName, first.RecipientTaxCode, first.RecipientVatNumber, first.RecipientKind, first.ReasonCode));
        Assert.Equal((1220m, 220m, 1000m, 200m, 40m, 1), (first.GrossAmount, first.NonTaxableAmount, first.TaxableAmount, first.WithheldAmount, first.ContributionsAmount, first.PaymentsCount));
        Assert.Equal((ItalianVatCuStatuses.Validated, first.Id), (again.Status, again.Id));
        Assert.Empty(again.ValidationErrors!);

        var issued = Assert.Single(await Issue.Handle(new(2025), CancellationToken.None));
        _harness.AddLine(person.Id, Guid.CreateVersion7(), "RT01", 200m);
        var kept = Assert.Single(await Build.Handle(new(2025), CancellationToken.None));
        var reissued = Assert.Single(await Issue.Handle(new(2025), CancellationToken.None));

        Assert.Equal((ItalianVatCuStatuses.Issued, ItalianTaxHarness.Now), (issued.Status, issued.IssuedAt));
        Assert.Equal((1220m, ItalianTaxHarness.Now), (kept.GrossAmount, reissued.IssuedAt));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Exactly(5));
    }

    [Fact]
    public async Task Build_MarksAnUnknownRecipientAsDraft_WhichCannotBeIssued()
    {
        _harness.AddLine(Guid.CreateVersion7(), Guid.CreateVersion7(), "RT01", 200m, reason: null);

        var draft = Assert.Single(await Build.Handle(new(2025), CancellationToken.None));
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Issue.Handle(new(2025), CancellationToken.None));
        var empty = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Issue.Handle(new(2024), CancellationToken.None));

        Assert.Equal((ItalianVatCuStatuses.Draft, "A", "legal"), (draft.Status, draft.ReasonCode, draft.RecipientKind));
        Assert.Equal(["cu_tax_code_missing", "cu_name_missing"], draft.ValidationErrors!.Select(e => e.Code));
        Assert.Equal((ItalianVatCuRefusals.ValidationFailed, ItalianVatCuRefusals.NothingToIssue), (error.Code, empty.Code));
    }

    [Fact]
    public async Task File_HasFixedRecordsAndControlTotals()
    {
        var person = _harness.AddPerson();
        _harness.AddLine(person.Id, Guid.CreateVersion7(), "RT01", 200m);
        _ = await Build.Handle(new(2025), CancellationToken.None);
        var query = new DownloadItalianVatCuFileQueryHandler(_harness.CuReader, _harness.Senders, _harness.Clock.Object);

        var file = await query.Handle(new(2025), CancellationToken.None);
        var validation = await new ValidateItalianVatCuQueryHandler(_harness.CuReader, _harness.Senders).Handle(new(2025), CancellationToken.None);

        var content = Encoding.ASCII.GetString(file.Content.Span);
        var records = content.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(("IT12345678903_CU_2025.txt", "text/plain; charset=US-ASCII", true), (file.FileName, file.ContentType, validation.Valid));
        Assert.Equal("ABCDEHZ", string.Concat(records.Select(r => r[0])));
        Assert.All(records, r => Assert.Equal((1898, 'A'), (r.Length, r[^1])));
        Assert.Equal("CUR25", records[0].Substring(15, 5));
        Assert.Equal("15032026", records[0].Substring(53, 8));
        Assert.Equal("ROSSI MARIO", records[3].Substring(41, 60).TrimEnd());
        Assert.Equal("000000000122000", records[4].Substring(42, 15));
        Assert.Equal("000000000000007", records[6].Substring(58, 9).PadLeft(15, '0'));
        Assert.Equal("000000000122000", records[6].Substring(67, 15));
    }

    [Fact]
    public async Task Preflight_ListsEveryProblemOfTheCompanyAndOfTheRecipients()
    {
        _harness.Tenant.SetFiscalIdentifiers("123", vatNumber: null, uidNumber: null);
        _harness.Tenant.MergeSettings(new Dictionary<string, System.Text.Json.JsonElement>(StringComparer.Ordinal)
        {
            ["postal_code"] = System.Text.Json.JsonElement.Parse("\"12\""),
        });
        var certification = new ItalianVatCuCertification(2025, Guid.CreateVersion7(), "A");
        certification.Rebuild(
            new ItalianVatCuContent(
                new ItalianVatCuRecipient("Bianchi", "12345678900", VatNumber: null, ItalianVatCuRecipient.Legal),
                "A",
                new ItalianVatCuFigures(99_999_999_999_999m, 0m, 1m, 0m, 0m, 1)),
            valid: true,
            "[]");
        _harness.Certifications.Items.Add(certification);

        var validation = await new ValidateItalianVatCuQueryHandler(_harness.CuReader, _harness.Senders).Handle(new(2025), CancellationToken.None);
        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            new DownloadItalianVatCuFileQueryHandler(_harness.CuReader, _harness.Senders, _harness.Clock.Object).Handle(new(2025), CancellationToken.None));

        Assert.False(validation.Valid);
        Assert.Equal(["cu_company_tax_code_invalid", "cu_company_address_invalid", "cu_tax_code_invalid", "cu_field_too_long"], validation.Errors.Select(e => e.Code));
        Assert.Equal(ItalianVatCuRefusals.ExportInvalid, error.Code);
    }

    [Fact]
    public async Task Pdf_NamesTheFileAndRefusesUnknownCertifications()
    {
        var person = _harness.AddPerson();
        _harness.AddLine(person.Id, Guid.CreateVersion7(), "RT01", 200m);
        var built = Assert.Single(await Build.Handle(new(2025), CancellationToken.None));
        var renderer = new Mock<IItalianVatCuRenderer>();
        _ = renderer.Setup(r => r.RenderAsync(It.IsAny<ItalianVatCuDocument>(), It.IsAny<CancellationToken>())).ReturnsAsync([1, 2]);
        var handler = new DownloadItalianVatCuPdfQueryHandler(_harness.Certifications, _harness.Senders, renderer.Object);

        var file = await handler.Handle(new(built.Id), CancellationToken.None);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new(Guid.CreateVersion7()), CancellationToken.None));
        var listed = await new ListItalianVatCuQueryHandler(_harness.CuReader).Handle(new(2025), CancellationToken.None);

        Assert.Equal(("cu-2025-RSSMRA80A01H501U-A.pdf", "application/pdf", 2), (file.FileName, file.ContentType, file.Content.Length));
        Assert.Equal(ItalianVatCuRefusals.CertificationNotFound, missing.Code);
        Assert.Equal(built.Id, Assert.Single(listed).Id);
    }

    [Theory]
    [InlineData("Àgnese  d'Øst", "AGNESE D OST")]
    [InlineData("Straße & Co. 1/2", "STRASSE & CO. 1/2")]
    [InlineData("  Æ Œ €  ", "AE OE")]
    public void Text_IsTransliterated(string text, string expected) => Assert.Equal(expected, ItalianVatCuText.Sanitize(text));
}
