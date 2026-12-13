// <copyright file="WmsManifestMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Wms.Manifests;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Mapping;

/// <summary>
/// Maps carrier manifests.
/// </summary>
public sealed class WmsManifestMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WmsManifestMappingProfile"/> class.
    /// </summary>
    public WmsManifestMappingProfile()
    {
        _ = CreateMap<WmsCarrierManifest, ManifestDto>()
            .ForMember(d => d.Carrier, o => o.Ignore())
            .ForMember(d => d.Shipments, o => o.Ignore());
    }
}
