// <copyright file="SubmitVlmRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Vlm;
using MediatR;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Handles <see cref="SubmitVlmRequestCommand"/>.
/// </summary>
/// <param name="service">The request service.</param>
/// <param name="reader">The presenter.</param>
/// <param name="currentUser">The caller.</param>
public sealed class SubmitVlmRequestCommandHandler(VlmRequestService service, VlmRequestReader reader, ICurrentUserService currentUser)
    : IRequestHandler<SubmitVlmRequestCommand, VlmRequestDto>
{
    /// <inheritdoc />
    public Task<VlmRequestDto> Handle(SubmitVlmRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VlmRequestDto> HandleCoreAsync(SubmitVlmRequestCommand command, CancellationToken cancellationToken)
    {
        var device = await service.DeviceAsync(command.DeviceId, cancellationToken).ConfigureAwait(false);
        var submission = new VlmSubmission(
            command.RequestType.Value!,
            command.TrayCode.Value!,
            command.Bay.Value,
            command.PositionCode.Value,
            command.StockItemId.Value,
            command.LotId.Value,
            command.Quantity.Value,
            PickingTaskId: null,
            PickingTaskLineId: null);
        var made = await service.SubmitAsync(device, submission, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([made], cancellationToken).ConfigureAwait(false))[0];
    }
}
