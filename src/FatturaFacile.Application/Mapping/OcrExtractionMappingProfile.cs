// <copyright file="OcrExtractionMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Domain.OcrExtraction;

namespace FatturaFacile.Application.Mapping;

/// <summary>Maps the document extraction entities.</summary>
public sealed class OcrExtractionMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="OcrExtractionMappingProfile"/> class.</summary>
    public OcrExtractionMappingProfile()
    {
        _ = CreateMap<OcrExtractionJob, OcrJobDto>();
    }
}
