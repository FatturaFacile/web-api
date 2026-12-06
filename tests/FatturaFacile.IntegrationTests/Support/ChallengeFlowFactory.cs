// <copyright file="ChallengeFlowFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An <see cref="ApiFactory"/> that captures the e-mails and the SMS messages with the second factor codes.
/// </summary>
public sealed class ChallengeFlowFactory : ApiFactory
{
    public CapturingAuthMailer Mailer { get; } = new();

    public CapturingSmsSender Sms { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services =>
        {
            _ = services.AddSingleton<IAuthMailer>(Mailer);
            _ = services.AddSingleton<ISmsSender>(Sms);
        });
    }
}
