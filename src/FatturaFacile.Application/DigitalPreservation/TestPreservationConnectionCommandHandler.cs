// <copyright file="TestPreservationConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Asks the conservator of the configuration whether it can be reached; a conservator that fails answers "not ok", never an error.</summary>
/// <param name="store">The configuration store.</param>
/// <param name="conservator">The conservator.</param>
/// <param name="logger">The logger.</param>
public sealed partial class TestPreservationConnectionCommandHandler(
    PreservationConfigurationStore store,
    IPreservationConservator conservator,
    ILogger<TestPreservationConnectionCommandHandler> logger)
    : IRequestHandler<TestPreservationConnectionCommand, PreservationConnectionDto>
{
    /// <summary>The message of a connection that works.</summary>
    public const string SuccessMessage = "Connection successful.";

    /// <summary>The message of a connection that fails.</summary>
    public const string FailureMessage = "The conservator could not be reached or refused the credentials.";

    /// <inheritdoc/>
    public Task<PreservationConnectionDto> Handle(TestPreservationConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The connection test to the conservator {Provider} failed.")]
    private static partial void LogTestFailed(ILogger logger, string provider, Exception exception);

    private async Task<PreservationConnectionDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var view = PreservationConfigurationPresenter.Present(await store.FindAsync(cancellationToken).ConfigureAwait(false));
        var ok = false;
        try
        {
            ok = await conservator.TestConnectionAsync(view.Provider, cancellationToken).ConfigureAwait(false);
        }
        catch (PreservationConservatorException exception)
        {
            LogTestFailed(logger, view.Provider, exception);
        }

        return new PreservationConnectionDto(ok, ok ? SuccessMessage : FailureMessage, view.Provider);
    }
}
