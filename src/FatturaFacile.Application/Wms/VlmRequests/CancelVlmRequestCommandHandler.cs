// <copyright file="CancelVlmRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="CancelVlmRequestCommand"/>.
/// </summary>
/// <param name="service">The request service.</param>
/// <param name="reader">The presenter.</param>
public sealed class CancelVlmRequestCommandHandler(VlmRequestService service, VlmRequestReader reader) : IRequestHandler<CancelVlmRequestCommand, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(CancelVlmRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmRequestDto> HandleCoreAsync(CancelVlmRequestCommand command, CancellationToken cancellationToken)
    {
        var record = await service.RequestAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        await service.CancelAsync(record, cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([record], cancellationToken).ConfigureAwait(false))[0];
    }
}
