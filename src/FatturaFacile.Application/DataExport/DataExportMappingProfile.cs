// <copyright file="DataExportMappingProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataExport;

namespace FatturaFacile.Application.DataExport;

/// <summary>The maps of the data exports.</summary>
public sealed class DataExportMappingProfile : Profile
{
    /// <summary>Initializes a new instance of the <see cref="DataExportMappingProfile"/> class.</summary>
    public DataExportMappingProfile()
    {
        _ = CreateMap<DataExportJob, ExportJobDto>().ForMember(d => d.IsDownloadable, o => o.Ignore());
        _ = CreateMap<DataExportSchedule, DataExportScheduleDto>();
    }
}
