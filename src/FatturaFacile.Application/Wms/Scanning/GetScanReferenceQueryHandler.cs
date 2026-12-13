// <copyright file="GetScanReferenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.ScannerDevices;
using FatturaFacile.Application.Wms.ScannerProfiles;
using FatturaFacile.Application.Wms.Scanning.Decoding;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Handles <see cref="GetScanReferenceQuery"/>.
/// </summary>
public sealed class GetScanReferenceQueryHandler : IRequestHandler<GetScanReferenceQuery, ScanReferenceDto>
{
    /// <inheritdoc />
    public Task<ScanReferenceDto> Handle(GetScanReferenceQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new ScanReferenceDto(
            [.. WmsScannerDrivers.All.Select(d => new ScanDriverReferenceDto(d, string.Equals(d, WmsScannerDrivers.UhfRfidReader, StringComparison.Ordinal), ScannerProvisioningBuilder.Defaults(d)))],
            [.. ScannerSymbologies.All],
            ScannerSymbologies.Defaults,
            ScannerProvisioningBuilder.DefaultFeedback(),
            ScanResolver.NearExpiryDays,
            WmsScanningDefaults.HeartbeatStaleMinutes,
            [.. Gs1Catalog.All.OrderBy(a => a.Key, StringComparer.Ordinal).Select(a => new ScanIdentifierDto(a.Key, a.Value.Key, a.Value.Kind, a.Value.Unit))]));
}
