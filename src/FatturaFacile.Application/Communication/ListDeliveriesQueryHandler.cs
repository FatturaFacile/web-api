// <copyright file="ListDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListDeliveriesQuery"/>.</summary>
/// <param name="logs">The delivery log.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDeliveriesQueryHandler(IRepository<DeliveryLog> logs, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListDeliveriesQuery, GridResult<DeliveryLogDto>>
{
    private const int MaxPerPage = 100;

    private static readonly GridColumnMap<DeliveryLog> Columns = new GridColumnMap<DeliveryLog>()
        .Add("id", l => l.Id)
        .Add("channel", l => l.Channel)
        .Add("driver", l => l.Driver)
        .Add("recipient", l => l.Recipient)
        .Add("subject", l => l.Subject)
        .Add("status", l => l.Status)
        .Add("message_type", l => l.MessageType)
        .Add("document_type", l => l.DocumentType)
        .Add("template_code", l => l.TemplateCode)
        .Add("created_at", l => l.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<DeliveryLogDto>> Handle(ListDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DeliveryLog> Filter(IQueryable<DeliveryLog> source, ListDeliveriesQuery request)
    {
        if (request.DocumentId is { } document)
        {
            source = source.Where(l => l.DocumentId == document);
        }

        if (request.DocumentType is { } documentType)
        {
            source = source.Where(l => l.DocumentType == documentType);
        }

        if (!string.IsNullOrEmpty(request.Channel))
        {
            source = source.Where(l => l.Channel == request.Channel);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            source = source.Where(l => l.Status == request.Status);
        }

        if (!string.IsNullOrEmpty(request.MessageType))
        {
            source = source.Where(l => l.MessageType == request.MessageType);
        }

        if (ListDeliveriesQueryValidator.Day(request.From) is { } from)
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            source = source.Where(l => l.CreatedAt >= start);
        }

        if (ListDeliveriesQueryValidator.Day(request.To) is { } to && to < DateOnly.MaxValue)
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            source = source.Where(l => l.CreatedAt < end);
        }

        return source;
    }

    private async Task<GridResult<DeliveryLogDto>> HandleCoreAsync(ListDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var source = Filter(logs.Query(), request).OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id);
        var bounded = request.Grid with { PerPage = Math.Min(request.Grid.PerPage, MaxPerPage) };
        var result = await grid.ExecuteAsync(source, Columns, bounded, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<DeliveryLogDto>(result.Values!);
        }

        var page = result.Page!;
        var items = page.Items.Select(mapper.Map<DeliveryLogDto>).ToList();
        return GridResult.FromPage(new GridPagedResult<DeliveryLogDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
