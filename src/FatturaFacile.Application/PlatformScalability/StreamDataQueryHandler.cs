// <copyright file="StreamDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Streams a dataset below the synchronous ceiling.</summary>
/// <param name="sources">The sources.</param>
/// <param name="access">The access.</param>
/// <param name="options">The options.</param>
/// <param name="time">The time.</param>
public sealed class StreamDataQueryHandler(PlatformDataSources sources, PlatformScaleAccess access, IOptions<PlatformScaleOptions> options, TimeProvider time)
    : IRequestHandler<StreamDataQuery, DataStreamDto>
{
    /// <inheritdoc/>
    public Task<DataStreamDto> Handle(StreamDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataStreamDto> HandleCoreAsync(StreamDataQuery request, CancellationToken cancellationToken)
    {
        var source = sources.Get(request.Resource);
        await access.RequireAsync(source.Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false);
        var max = options.Value.MaxSyncRows;
        if (await source.CountAsync(request.Filter, cancellationToken).ConfigureAwait(false) > max)
        {
            throw PlatformScaleErrors.StreamTooLarge(max);
        }

        var format = request.Format ?? "csv";
        var name = string.Create(CultureInfo.InvariantCulture, $"{source.Key}-{time.GetUtcNow().UtcDateTime:yyyyMMdd-HHmmss}.{format}");
        return new DataStreamDto(name, PlatformRowWriter.ContentType(format), (output, token) => PlatformExporter.WriteAsync(source, request.Filter, format, output, token));
    }
}
