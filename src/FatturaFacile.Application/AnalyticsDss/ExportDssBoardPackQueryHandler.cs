// <copyright file="ExportDssBoardPackQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Handles <see cref="ExportDssBoardPackQuery"/>.</summary>
/// <param name="overview">The overview builder.</param>
/// <param name="bridge">The bridge builder.</param>
/// <param name="matrix">The matrix builder.</param>
/// <param name="master">The master data.</param>
/// <param name="renderer">The renderer.</param>
/// <param name="user">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportDssBoardPackQueryHandler(
    DssOverviewBuilder overview,
    DssBridgeBuilder bridge,
    DssMatrixBuilder matrix,
    DssMasterData master,
    DssBoardPackRenderer renderer,
    ICurrentUserService user,
    IDateTimeProvider clock)
    : IRequestHandler<ExportDssBoardPackQuery, DssBoardPackFile>
{
    private const int CustomerRows = 50;

    /// <inheritdoc/>
    public Task<DssBoardPackFile> Handle(ExportDssBoardPackQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DssBoardPackFile> HandleCoreAsync(ExportDssBoardPackQuery request, CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var filter = DssPeriodResolver.Resolve(request.Filter, today);
        var locale = LocaleCode.ResolveBestMatch(request.Locale ?? user.Locale) ?? LocaleCode.English;
        var directory = await master.DirectoryAsync(cancellationToken).ConfigureAwait(false);
        var content = new DssBoardPackContent(
            await overview.BuildAsync(filter, cancellationToken).ConfigureAwait(false),
            await bridge.BuildAsync(filter, cancellationToken).ConfigureAwait(false),
            await matrix.BuildAsync(filter, DssVocabulary.Customer, CustomerRows, cancellationToken).ConfigureAwait(false),
            directory.TenantName,
            today);

        return await renderer.RenderAsync(content, request.Format ?? DssVocabulary.Pdf, locale, cancellationToken).ConfigureAwait(false);
    }
}
