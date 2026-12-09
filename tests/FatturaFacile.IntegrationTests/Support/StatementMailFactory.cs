// <copyright file="StatementMailFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Statements;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API with a mail transport for the commission statements that keeps the messages.
/// </summary>
public sealed class StatementMailFactory : ApiFactory
{
    /// <summary>Gets the transport.</summary>
    public CapturingStatementMailer Mailer { get; } = new();

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddSingleton<ICommissionStatementMailer>(Mailer));
    }
}
