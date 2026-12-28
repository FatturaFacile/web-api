// <copyright file="ExportJobPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataExport;

namespace FatturaFacile.Application.DataExport;

/// <summary>Turns exports into their representation.</summary>
/// <param name="mapper">The mapper.</param>
/// <param name="time">The clock.</param>
public sealed class ExportJobPresenter(IMapper mapper, TimeProvider time)
{
    /// <summary>Presents an export.</summary>
    /// <param name="job">The export.</param>
    /// <returns>The representation.</returns>
    public ExportJobDto Present(DataExportJob job)
    {
        ArgumentNullException.ThrowIfNull(job);
        return mapper.Map<ExportJobDto>(job) with { IsDownloadable = job.IsDownloadable(time.GetUtcNow().UtcDateTime) };
    }
}
