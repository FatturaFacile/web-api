// <copyright file="AssociationDataSubjectAndProtocolTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.DataSubjects;
using FatturaFacile.Application.Associations.Protocol;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Unit tests of the rules of the data subject requests and the protocol register (T2-22).</summary>
public sealed class AssociationDataSubjectAndProtocolTests
{
    /// <summary>A request needs a known right, a requester and a past date.</summary>
    [Fact]
    public void Request_IsValidated()
    {
        var validator = new ReceiveDataSubjectRequestCommandValidator(TimeProvider.System);
        var valid = new ReceiveDataSubjectRequestCommand("access", MemberId: null, "Mario", RequesterContact: null, Details: null, ReceivedAt: null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.False(validator.Validate(valid with { Kind = "whim" }).IsValid);
        Assert.False(validator.Validate(valid with { RequesterName = string.Empty }).IsValid);
        Assert.False(validator.Validate(valid with { RequesterContact = new string('a', 256) }).IsValid);
        Assert.False(validator.Validate(valid with { Details = new string('a', 10001) }).IsValid);
        Assert.False(validator.Validate(valid with { ReceivedAt = DateTimeOffset.UtcNow.AddDays(1) }).IsValid);
    }

    /// <summary>An answer and an extension need a text.</summary>
    [Fact]
    public void Closing_NeedsAText()
    {
        var id = Guid.NewGuid();

        Assert.True(new CompleteDataSubjectRequestCommandValidator().Validate(new CompleteDataSubjectRequestCommand(id, "Done")).IsValid);
        Assert.False(new CompleteDataSubjectRequestCommandValidator().Validate(new CompleteDataSubjectRequestCommand(id, Outcome: null)).IsValid);
        Assert.True(new RejectDataSubjectRequestCommandValidator().Validate(new RejectDataSubjectRequestCommand(id, "No")).IsValid);
        Assert.False(new RejectDataSubjectRequestCommandValidator().Validate(new RejectDataSubjectRequestCommand(id, string.Empty)).IsValid);
        Assert.True(new ExtendDataSubjectRequestCommandValidator().Validate(new ExtendDataSubjectRequestCommand(id, "Many")).IsValid);
        Assert.False(new ExtendDataSubjectRequestCommandValidator().Validate(new ExtendDataSubjectRequestCommand(id, new string('a', 501))).IsValid);
    }

    /// <summary>A registration needs a direction, a correspondent, a subject and an accepted file.</summary>
    [Fact]
    public void Protocol_IsValidated()
    {
        var validator = new RegisterProtocolEntryCommandValidator(Options.Create(new AssociationOptions { UploadMaxKilobytes = 1 }));
        var valid = new RegisterProtocolEntryCommand("internal", "2026-01-31", DocumentDate: null, "Board", "Resolution", Category: null, MeetingId: null, FileName: null, ContentType: null, Content: null);

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { FileName = "a.PDF", Content = new byte[10] }).IsValid);
        Assert.False(validator.Validate(valid with { Direction = "sideways" }).IsValid);
        Assert.False(validator.Validate(valid with { RegisteredOn = "31/01/2026" }).IsValid);
        Assert.False(validator.Validate(valid with { DocumentDate = "soon" }).IsValid);
        Assert.False(validator.Validate(valid with { Correspondent = string.Empty }).IsValid);
        Assert.False(validator.Validate(valid with { Subject = new string('a', 501) }).IsValid);
        Assert.False(validator.Validate(valid with { MeetingId = "x" }).IsValid);
        Assert.False(validator.Validate(valid with { FileName = "a.exe", Content = new byte[10] }).IsValid);
        Assert.False(validator.Validate(valid with { FileName = "a.pdf", Content = new byte[1025] }).IsValid);
        Assert.False(validator.Validate(valid with { FileName = "a.pdf", Content = Array.Empty<byte>() }).IsValid);
    }

    /// <summary>A cancellation needs a reason.</summary>
    [Fact]
    public void Cancellation_NeedsAReason()
    {
        var validator = new CancelProtocolEntryCommandValidator();

        Assert.True(validator.Validate(new CancelProtocolEntryCommand(Guid.NewGuid(), "Duplicate")).IsValid);
        Assert.False(validator.Validate(new CancelProtocolEntryCommand(Guid.NewGuid(), Reason: null)).IsValid);
    }
}
