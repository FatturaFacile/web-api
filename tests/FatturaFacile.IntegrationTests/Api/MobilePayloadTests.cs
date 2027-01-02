// <copyright file="MobilePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Mobile;
using FatturaFacile.Application.Mobile.Approvals;
using FatturaFacile.Application.Mobile.Auth;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Mobile.Payslips;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class MobilePayloadTests
{
    [Fact]
    public async Task Authorize_KeepsThePasswordAsSentAndIgnoresABlankDeviceToken()
    {
        var validator = new AcceptAllValidator<AuthorizePkceCommand>();

        var typed = await MobilePayload.AuthorizeAsync(Json(/*lang=json,strict*/ """{ "password": " secret " }"""), "token", validator, CancellationToken.None);
        var numeric = await MobilePayload.AuthorizeAsync(Json(/*lang=json,strict*/ """{ "password": 5 }"""), " ", validator, CancellationToken.None);
        var none = await MobilePayload.AuthorizeAsync(Json("[]"), trustedDeviceToken: null, validator, CancellationToken.None);

        Assert.Equal((" secret ", "token"), (typed.Password, typed.TrustedDeviceToken));
        Assert.Equal((null, null), (numeric.Password, numeric.TrustedDeviceToken));
        Assert.Null(none.Password);
    }

    [Theory]
    [InlineData("""{ "idempotency_key": "body" }""", "header", "body")]
    [InlineData("""{}""", "header", "header")]
    [InlineData("""{}""", " ", null)]
    [InlineData("""{}""", null, null)]
    public async Task Decide_TakesTheKeyOfTheBodyThenOfTheHeader(string body, string? header, string? expected)
    {
        var command = await MobilePayload.DecideAsync(Guid.NewGuid(), Json(body), header, new AcceptAllValidator<DecideApprovalCommand>(), CancellationToken.None);

        Assert.Equal(expected, command.IdempotencyKey);
    }

    [Fact]
    public async Task Manifest_ReadsEveryEntryOrNone()
    {
        var validator = new AcceptAllValidator<UpdateManifestCommand>();

        var sent = await MobilePayload.UpdateManifestAsync(Json(/*lang=json,strict*/ """{ "entities": [ { "entity_name": "invoices", "record_count": 3, "storage_bytes": 10 }, {} ] }"""), validator, CancellationToken.None);
        var none = await MobilePayload.UpdateManifestAsync(Json("{}"), validator, CancellationToken.None);

        Assert.Equal(2, sent.Entities!.Count);
        Assert.Equal(("invoices", 3), (sent.Entities[0].EntityName, sent.Entities[0].RecordCount));
        Assert.Null(none.Entities);
    }

    [Fact]
    public async Task Payslip_ReadsTheFormAndTheFile()
    {
        var user = Guid.NewGuid();
        var form = Form(("user_id", user.ToString("D")), ("document_type", "payslip"), ("period_year", "2031"), ("period_month", "4"), ("title", " "));
        var file = new FormFile(new MemoryStream([1, 2, 3]), 0, 3, "file", "p.pdf");
        var empty = new FormFile(new MemoryStream(), 0, 0, "file", "p.pdf");

        var command = await MobilePayload.PublishPayslipAsync(form, file, new AcceptAllValidator<PublishPayslipCommand>(), CancellationToken.None);
        var bare = await MobilePayload.PublishPayslipAsync(Form(), empty, new AcceptAllValidator<PublishPayslipCommand>(), CancellationToken.None);

        Assert.Equal((user, 2031, 4, null), (command.UserId, command.PeriodYear, command.PeriodMonth, command.Title));
        Assert.Equal(3L, command.FileLength);
        Assert.Equal(3, command.File!.Value.Length);
        Assert.Null(bare.FileLength);
        Assert.Null(bare.File);
    }

    [Fact]
    public async Task Payslip_ReportsAPeriodThatIsNotANumber() =>
        Assert.Equal(
            ["period_year"],
            await RefusedAsync(() => MobilePayload.PublishPayslipAsync(Form(("period_year", "soon")), file: null, new AcceptAllValidator<PublishPayslipCommand>(), CancellationToken.None)));

    private static FormCollection Form(params (string Key, string Value)[] fields) =>
        new(fields.ToDictionary(f => f.Key, f => new StringValues(f.Value), StringComparer.Ordinal));
}
