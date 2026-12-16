// <copyright file="DunningFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dispatch;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The API host with a scripted dunning transport, so that no test sends a real message.
/// </summary>
public sealed class DunningFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        base.ConfigureWebHost(builder);
        _ = builder.ConfigureTestServices(services => services.AddScoped<IDunningNoticeTransport, ScriptedTransport>());
    }

    /// <summary>
    /// A transport that delivers every notice, except the ones addressed to a recipient that contains "fail".
    /// </summary>
    public sealed class ScriptedTransport : IDunningNoticeTransport
    {
        /// <inheritdoc/>
        public Task<DunningDeliveryResult> DeliverAsync(DunningDelivery delivery, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(delivery);
            var result = delivery.Recipient.Contains("fail", StringComparison.OrdinalIgnoreCase)
                ? DunningDeliveryResult.Failed("The mailbox is full.")
                : DunningDeliveryResult.Delivered("msg-" + delivery.NoticeId.ToString("N")[..8]);
            return Task.FromResult(result);
        }
    }
}
