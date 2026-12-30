// <copyright file="TestOaiConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="TestOaiConnectionCommand"/>. A failure is an outcome, not an error.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestOaiConnectionCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiSettingPresenter presenter, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<TestOaiConnectionCommand, OaiConnectionTestDto>
{
    /// <inheritdoc/>
    public Task<OaiConnectionTestDto> Handle(TestOaiConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiConnectionTestDto> HandleCoreAsync(TestOaiConnectionCommand request, CancellationToken cancellationToken)
    {
        var setting = await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false);
        var result = string.IsNullOrEmpty(setting.ApiToken)
            ? new OaiConnectionResultDto(OaiConnectionStatuses.Failed, LatencyMs: null, "token_missing", [])
            : await RunAsync(setting, cancellationToken).ConfigureAwait(false);

        setting.ConnectionStatus = result.Status;
        setting.LastConnectionTestedAt = clock.UtcNow;
        setting.LastConnectionLatencyMs = result.LatencyMs;
        setting.LastConnectionMessage = OaiText.Cut(result.Message, 400);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new OaiConnectionTestDto(result, presenter.Present(setting, request.RequestBaseUrl));
    }

    private async Task<OaiConnectionResultDto> RunAsync(OaiSetting setting, CancellationToken cancellationToken)
    {
        var target = gateway.Open(setting, requireEnabled: false);
        var enabled = setting.EnabledCountries.Split(',', StringSplitOptions.RemoveEmptyEntries);
        List<OaiConnectionCheckDto> checks = [];
        foreach (var country in enabled.Length == 0 ? [OaiCountries.Italy] : enabled)
        {
            var reply = await gateway.TrySendAsync(target, OaiGatewayRequest.ListConfigurations(country), cancellationToken).ConfigureAwait(false);
            checks.Add(reply.IsSuccess
                ? new OaiConnectionCheckDto(country, Ok: true, reply.DurationMs, reply.Records().Count, Message: null, Code: null)
                : new OaiConnectionCheckDto(country, Ok: false, reply.DurationMs, Configurations: null, reply.ErrorMessage, OaiErrors.CodeFor(reply.Status)));
        }

        var failed = checks.Find(c => !c.Ok);
        var latency = (int)Math.Round(checks.Average(c => c.LatencyMs ?? 0), MidpointRounding.AwayFromZero);
        return new OaiConnectionResultDto(
            failed is null ? OaiConnectionStatuses.Connected : OaiConnectionStatuses.Failed,
            latency,
            failed?.Message ?? "ok",
            checks);
    }
}
