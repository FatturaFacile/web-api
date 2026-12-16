// <copyright file="PollVlmRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Vlm;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="PollVlmRequestCommand"/>.
/// </summary>
/// <param name="service">The request service.</param>
/// <param name="reader">The presenter.</param>
public sealed class PollVlmRequestCommandHandler(VlmRequestService service, VlmRequestReader reader) : IRequestHandler<PollVlmRequestCommand, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(PollVlmRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmRequestDto> HandleCoreAsync(PollVlmRequestCommand command, CancellationToken cancellationToken)
    {
        var record = await service.RequestAsync(command.RequestId, cancellationToken).ConfigureAwait(false);
        await service.PollAsync(record, cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([record], cancellationToken).ConfigureAwait(false))[0];
    }
}
