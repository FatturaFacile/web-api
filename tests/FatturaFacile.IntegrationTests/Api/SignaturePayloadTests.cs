// <copyright file="SignaturePayloadTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.ElectronicSignature;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Http;
using static FatturaFacile.IntegrationTests.Support.PayloadBody;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SignaturePayloadTests
{
    [Fact]
    public async Task Graphometric_ReadsTheStrokesTheCanvasTheDeviceAndTheIdentity()
    {
        var command = await Graphometric(Json(/*lang=json,strict*/ """
            {
              "strokes": [ { "x": 1, "y": 2, "pressure": 0.5, "t": 10, "stroke": 1, "tilt_x": 3, "tilt_y": 4 }, {} ],
              "canvas": { "width": 300, "height": 100 },
              "device": { "name": "pad", "pressure_supported": true },
              "identity": { "fiscal_code": "ABC", "ahv_number": null }
            }
            """));

        Assert.Equal(2, command.Strokes!.Count);
        Assert.Equal((1d, 0.5d), (command.Strokes[0].X, command.Strokes[0].Pressure));
        Assert.Null(command.Strokes[1].X);
        Assert.Equal(300, command.Canvas!.Width);
        Assert.Equal("pad", command.Device!.Name);
        Assert.Equal(["ahv_number", "fiscal_code"], command.Identity!.Keys.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Graphometric_AnEmptyBodyHasNoStrokesNoCanvasAndNoIdentity()
    {
        var command = await Graphometric(Json("{}"));

        Assert.Null(command.Strokes);
        Assert.Null(command.Canvas);
        Assert.Null(command.Device);
        Assert.Null(command.Identity);
    }

    [Fact]
    public async Task Create_ReadsTheRecipientsTheRemindersAndTheFile()
    {
        var file = new FormFile(new MemoryStream([1, 2, 3]), 0, 3, "file", "contract.pdf");
        var body = Json(/*lang=json,strict*/ """
            {
              "reminder_days": [ 3, "x", 1.5 ],
              "send": true,
              "recipients": [
                { "full_name": "Ada", "identity_metadata": { "fiscal_code": "ABC" }, "signature_box": { "page": 1, "x": 2 } },
                {}
              ]
            }
            """);

        var command = await Create(body, file);

        Assert.Equal("contract.pdf", command.File!.FileName);
        Assert.Equal([3, 0, 0], command.ReminderDays);
        Assert.True(command.Send);
        Assert.Equal(2, command.Recipients!.Count);
        Assert.Equal("ABC", command.Recipients[0].Identity!.FiscalCode);
        Assert.Equal(2d, command.Recipients[0].SignatureBox!.X);
        Assert.Null(command.Recipients[1].Identity);
        Assert.Null(command.Recipients[1].SignatureBox);
    }

    [Fact]
    public async Task Create_AnEmptyBodyHasNothingToSend()
    {
        var command = await Create(Json("{}"), file: null);

        Assert.Null(command.File);
        Assert.Null(command.ReminderDays);
        Assert.Null(command.Recipients);
        Assert.False(command.Send);
    }

    [Fact]
    public async Task ReadFile_ReadsAtMostOneByteOverTheLimit()
    {
        var file = new FormFile(new MemoryStream([1, 2, 3, 4]), 0, 4, "file", "a.pdf");

        Assert.Equal(3, (await SignaturePayload.ReadFileAsync(file, 2, CancellationToken.None)).Length);
    }

    private static Task<RecordGraphometricSignatureCommand> Graphometric(JsonElement body) =>
        SignaturePayload.GraphometricAsync(Guid.NewGuid(), Guid.NewGuid(), body, ip: null, userAgent: null, new AcceptAllValidator<RecordGraphometricSignatureCommand>(), CancellationToken.None);

    private static Task<CreateSignatureEnvelopeCommand> Create(JsonElement body, IFormFile? file) =>
        SignaturePayload.CreateAsync(body, file, ip: null, userAgent: null, new AcceptAllValidator<CreateSignatureEnvelopeCommand>(), CancellationToken.None);
}
