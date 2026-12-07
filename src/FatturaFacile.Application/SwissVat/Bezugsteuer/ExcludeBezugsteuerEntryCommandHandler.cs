// <copyright file="ExcludeBezugsteuerEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;
using MediatR;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Handles <see cref="ExcludeBezugsteuerEntryCommand"/>: a detected or confirmed entry becomes excluded; a declared entry is
/// frozen (422).
/// </summary>
/// <param name="entries">The reverse-charge entry repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExcludeBezugsteuerEntryCommandHandler(IRepository<SwissVatBezugsteuerEntry> entries, IUnitOfWork unitOfWork)
    : IRequestHandler<ExcludeBezugsteuerEntryCommand, SwissVatBezugsteuerDto>
{
    /// <inheritdoc/>
    public Task<SwissVatBezugsteuerDto> Handle(ExcludeBezugsteuerEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissVatBezugsteuerDto> HandleCoreAsync(ExcludeBezugsteuerEntryCommand command, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw SwissVatRefusals.BezugsteuerMissing();
        if (entry.IsDeclared)
        {
            throw SwissVatRefusals.EntryDeclared();
        }

        entry.Exclude();
        entries.Update(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SwissVatBezugsteuerDto.From(entry);
    }
}
