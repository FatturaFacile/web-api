// <copyright file="QualityComplaintRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Complaints;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Quality;

/// <summary>The input rules of complaints.</summary>
public sealed class QualityComplaintRulesTests
{
    [Fact]
    public void Registration_RequiresTheCustomerAndTheDescription()
    {
        var failures = new List<ValidationFailure>();

        ComplaintRules.Check(failures, new CreateComplaintCommand(), creating: true);

        Assert.Equal(["customer_name", "description"], failures.Select(f => f.PropertyName));
    }

    [Fact]
    public void Change_AcceptsAnEmptyBody()
    {
        var failures = new List<ValidationFailure>();

        ComplaintRules.Check(failures, new UpdateComplaintCommand(), creating: false);

        Assert.Empty(failures);
    }

    [Fact]
    public void Change_RefusesClearedAndUnknownValues()
    {
        var failures = new List<ValidationFailure>();
        var command = new UpdateComplaintCommand
        {
            CustomerName = new Optional<string?>(value: null),
            ReceivedAt = new Optional<DateOnly?>(value: null),
            Channel = new Optional<string?>("fax"),
            Severity = new Optional<string?>("huge"),
        };

        ComplaintRules.Check(failures, command, creating: false);

        Assert.Equal(["customer_name", "channel", "severity", "received_at"], failures.Select(f => f.PropertyName));
    }
}
