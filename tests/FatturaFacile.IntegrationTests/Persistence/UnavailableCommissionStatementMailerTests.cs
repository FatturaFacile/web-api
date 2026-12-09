// <copyright file="UnavailableCommissionStatementMailerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.AgentCommissions;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class UnavailableCommissionStatementMailerTests
{
    [Fact]
    public async Task SendAsync_AlwaysFailsWithTheUnavailableCode()
    {
        var mailer = new UnavailableCommissionStatementMailer();
        var mail = new CommissionStatementMail("anna@agents.test", "Subject", "Body", "statement-EC-1.pdf", new byte[] { 1, 2, 3 });

        var error = await Assert.ThrowsAsync<ServiceUnavailableException>(() => mailer.SendAsync(mail, CancellationToken.None));

        Assert.Equal(UnavailableCommissionStatementMailer.UnavailableCode, error.Code);
        Assert.Equal("agent_commissions_statement_mail_unavailable", error.Code);
    }
}
