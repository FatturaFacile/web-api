// <copyright file="RetryVlmRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="RetryVlmRequestCommand"/>.
/// </summary>
/// <param name="service">The request service.</param>
/// <param name="reader">The presenter.</param>
public sealed class RetryVlmRequestCommandHandler(VlmRequestService service, VlmRequestReader reader) : IRequestHandler<RetryVlmRequestCommand, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(RetryVlmRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmRequestDto> HandleCoreAsync(RetryVlmRequestCommand command, CancellationToken cancellationToken)
    {
        var record = await service.RequestAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        await service.RetryAsync(record, cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([record], cancellationToken).ConfigureAwait(false))[0];
    }
}
