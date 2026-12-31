// <copyright file="PrintMinutesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Handles <see cref="PrintMinutesQuery"/>.</summary>
/// <param name="gate">The capabilities.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="document">The layout.</param>
public sealed class PrintMinutesQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMinutes> minutes,
    MinutesDocument document)
    : IRequestHandler<PrintMinutesQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(PrintMinutesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(PrintMinutesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var found = await MinutesRules.RequireAsync(minutes, request.Id, cancellationToken).ConfigureAwait(false);
        var content = await document.RenderAsync(found, cancellationToken).ConfigureAwait(false);
        return new AssociationFileDto(content, "application/pdf", $"minutes-{found.Number ?? found.Id.ToString("D")}.pdf");
    }
}
