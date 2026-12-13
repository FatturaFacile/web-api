// <copyright file="WmsScanEventMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.Scanning;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps scan events.
/// </summary>
public sealed class WmsScanEventMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsScanEventMappingProfile"/> class.
    /// </summary>
    public WmsScanEventMappingProfile()
    {
        _ = CreateMap<WmsScanEvent, ScanEventDto>()
            .ForMember(d => d.DeviceName, o => o.Ignore());
    }
}
