// <copyright file="ArubaEInvoicingValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Grid;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the requests of the Aruba e-invoicing module.</summary>
public sealed class ArubaEInvoicingValidatorTests
{
    private static readonly IReadOnlyList<Guid?> OneId = [Guid.NewGuid()];

    /// <summary>A download request needs a direction, from 1 to 100 invoices and known documents.</summary>
    [Fact]
    public void Download_ChecksTheDirectionTheInvoicesAndTheTypes()
    {
        var validator = new RequestArubaDownloadCommandValidator();

        Assert.True(validator.Validate(new RequestArubaDownloadCommand("in", OneId, ["xml", "zip", "pdd", "preview"])).IsValid);
        Assert.Equal(["direction", "ids", "types"], validator.Validate(new RequestArubaDownloadCommand(null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["ids", "types"], validator.Validate(new RequestArubaDownloadCommand("out", [], [])).Errors.Select(e => e.PropertyName));
        Assert.Equal("direction", Assert.Single(validator.Validate(new RequestArubaDownloadCommand("sideways", OneId, ["xml"])).Errors).PropertyName);
        Assert.Equal("ids", Assert.Single(validator.Validate(new RequestArubaDownloadCommand("in", [.. Enumerable.Range(0, 101).Select(_ => (Guid?)Guid.NewGuid())], ["xml"])).Errors).PropertyName);
        Assert.Equal(["ids.0", "ids.1"], validator.Validate(new RequestArubaDownloadCommand("in", [null, Guid.Empty], ["xml"])).Errors.Select(e => e.PropertyName));
        Assert.Equal(["types.1"], validator.Validate(new RequestArubaDownloadCommand("in", OneId, ["xml", "csv"])).Errors.Select(e => e.PropertyName));
    }

    /// <summary>An answer is EC01 or EC02, and a refusal needs a reason of at most 255 characters.</summary>
    [Fact]
    public void Esito_ChecksTheCodeAndTheReason()
    {
        var validator = new SendArubaEsitoCommandValidator();
        var id = Guid.NewGuid();

        Assert.True(validator.Validate(new SendArubaEsitoCommand(id, "EC01", null)).IsValid);
        Assert.True(validator.Validate(new SendArubaEsitoCommand(id, "EC02", "Wrong amount")).IsValid);
        Assert.Equal("esito", Assert.Single(validator.Validate(new SendArubaEsitoCommand(id, null, null)).Errors).PropertyName);
        Assert.Equal("esito", Assert.Single(validator.Validate(new SendArubaEsitoCommand(id, "EC03", null)).Errors).PropertyName);
        Assert.Equal("description", Assert.Single(validator.Validate(new SendArubaEsitoCommand(id, "EC02", null)).Errors).PropertyName);
        Assert.Equal("description", Assert.Single(validator.Validate(new SendArubaEsitoCommand(id, "EC02", "  ")).Errors).PropertyName);
        Assert.Equal("description", Assert.Single(validator.Validate(new SendArubaEsitoCommand(id, "EC01", new string('a', 256))).Errors).PropertyName);
    }

    /// <summary>A financial communication needs a known type, a file within the size limit and a short user.</summary>
    [Fact]
    public void FinancialCommunication_ChecksTheTypeTheFileAndTheUser()
    {
        var validator = new SubmitArubaFinancialCommunicationCommandValidator(Options.Create(new ArubaEInvoicingOptions { MaxFileBytes = 2048 }));
        ReadOnlyMemory<byte>? small = new byte[] { 1, 2, 3 };
        ReadOnlyMemory<byte>? large = new byte[2049];

        Assert.True(validator.Validate(new SubmitArubaFinancialCommunicationCommand("DTE", "a.zip", small, "user")).IsValid);
        Assert.Equal(["comunication_type", "file"], validator.Validate(new SubmitArubaFinancialCommunicationCommand(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal("comunication_type", Assert.Single(validator.Validate(new SubmitArubaFinancialCommunicationCommand("XXX", "a.zip", small, null)).Errors).PropertyName);
        Assert.Equal("file", Assert.Single(validator.Validate(new SubmitArubaFinancialCommunicationCommand("DTR", " ", small, null)).Errors).PropertyName);
        Assert.Contains("2 kilobytes", Assert.Single(validator.Validate(new SubmitArubaFinancialCommunicationCommand("ANN", "a.zip", large, null)).Errors).ErrorMessage, StringComparison.Ordinal);
        Assert.Equal("aruba_user_id", Assert.Single(validator.Validate(new SubmitArubaFinancialCommunicationCommand("DTE", "a.zip", small, new string('u', 191))).Errors).PropertyName);
    }

    /// <summary>The list accepts the known states, flags and a page size from 1 to 100.</summary>
    [Fact]
    public void Transmissions_ChecksTheFilters()
    {
        var validator = new ListArubaTransmissionsQueryValidator();
        var grid = new GridRequest();

        Assert.True(validator.Validate(new ListArubaTransmissionsQuery("in", grid, null, null, null, null, null)).IsValid);
        Assert.True(validator.Validate(new ListArubaTransmissionsQuery("out", new GridRequest(1, 100), "delivered", "term", new DateOnly(2026, 1, 1), new DateOnly(2026, 2, 1), "TRUE")).IsValid);
        Assert.Equal("status", Assert.Single(validator.Validate(new ListArubaTransmissionsQuery("in", grid, "lost", null, null, null, null)).Errors).PropertyName);
        Assert.Equal("search", Assert.Single(validator.Validate(new ListArubaTransmissionsQuery("in", grid, null, new string('s', 101), null, null, null)).Errors).PropertyName);
        Assert.Equal("imported", Assert.Single(validator.Validate(new ListArubaTransmissionsQuery("in", grid, null, null, null, null, "maybe")).Errors).PropertyName);
        Assert.Equal("per_page", Assert.Single(validator.Validate(new ListArubaTransmissionsQuery("in", new GridRequest { PerPage = 101 }, null, null, null, null, null)).Errors).PropertyName);
    }
}
