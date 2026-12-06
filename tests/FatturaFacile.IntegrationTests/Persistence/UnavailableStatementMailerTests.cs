// <copyright file="UnavailableStatementMailerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Insights;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Infrastructure.Crm;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class UnavailableStatementMailerTests
{
    [Fact]
    public async Task SendAsync_AlwaysFailsWithTheUnavailableCode()
    {
        var mailer = new UnavailableStatementMailer();
        var statement = new ContactStatementDto(
            new ContactSummaryDto(Guid.CreateVersion7(), "Acme", ContactTypes.Customer, "CH", null, null),
            "billing@acme.test",
            new DateTime(2025, 1, 31, 0, 0, 0, DateTimeKind.Utc),
            [],
            0m);

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => mailer.SendAsync(statement, "billing@acme.test", CancellationToken.None));

        Assert.Equal(UnavailableStatementMailer.UnavailableCode, error.Code);
        Assert.Equal("statement_mail_unavailable", error.Code);
    }
}
