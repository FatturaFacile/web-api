// <copyright file="DangerousGoodsFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Communication;
using FatturaFacile.Domain.Communication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A host whose mail channel keeps the messages and whose dispatch worker only runs when a test asks.</summary>
public sealed class DangerousGoodsFactory : ApiFactory
{
    private readonly RecordingTransport _transport = new();

    /// <summary>Gets the messages that left the application.</summary>
    public IReadOnlyCollection<TransportMessage> Sent => _transport.Messages;

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["DangerousGoods:SdsDispatch:Worker:Enabled"] = "false";
    }

    /// <inheritdoc/>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureTestServices(services => services.Replace(ServiceDescriptor.Singleton<ICommunicationTransport>(_transport)));
    }

    private sealed class RecordingTransport : ICommunicationTransport
    {
        private readonly ConcurrentQueue<TransportMessage> _messages = new();

        public IReadOnlyCollection<TransportMessage> Messages => _messages;

        public Task<TransportResult> SendAsync(TransportMessage message, CancellationToken cancellationToken)
        {
            _messages.Enqueue(message);
            return Task.FromResult(new TransportResult(DeliveryStatuses.Sent, "TEST-" + Guid.CreateVersion7().ToString("N")));
        }
    }
}
