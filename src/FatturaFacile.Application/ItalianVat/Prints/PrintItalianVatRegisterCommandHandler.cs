// <copyright file="PrintItalianVatRegisterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// Handles <see cref="PrintItalianVatRegisterCommand"/> (Laravel "VatRegisterService::definitivePrint"): assigns the page numbers
/// and the virtual stamp, fixes the content hash and locks every printed line. The protocols must follow the previous print
/// without gaps.
/// </summary>
/// <param name="provider">The sectional provider.</param>
/// <param name="entries">The register line repository.</param>
/// <param name="goods">The goods movement repository.</param>
/// <param name="prints">The print repository.</param>
/// <param name="store">The register store.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PrintItalianVatRegisterCommandHandler(
    ItalianVatSectionProvider provider,
    IRepository<ItalianVatRegisterEntry> entries,
    IRepository<ItalianVatGoodsMovement> goods,
    IRepository<ItalianVatRegisterPrint> prints,
    IItalianVatRegisterStore store,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<PrintItalianVatRegisterCommand, ItalianVatRegisterPrintDto>
{
    /// <summary>The lines of a printed page.</summary>
    public const int EntriesPerPage = 40;

    /// <inheritdoc/>
    public Task<ItalianVatRegisterPrintDto> Handle(PrintItalianVatRegisterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureContiguous(IReadOnlyList<ItalianVatPrintLine> lines, int previousLast)
    {
        var expected = previousLast + 1;
        foreach (var line in lines)
        {
            if (line.Protocol != expected)
            {
                throw ItalianVatRefusals.Gap(expected, line.Protocol);
            }

            expected++;
        }
    }

    private async Task<ItalianVatRegisterPrintDto> HandleCoreAsync(PrintItalianVatRegisterCommand command, CancellationToken cancellationToken)
    {
        var year = command.Year!.Value;
        var to = command.PeriodTo!.Value;
        if (to > DateOnly.FromDateTime(clock.UtcNow) || to.Year != year)
        {
            throw ItalianVatRefusals.PrintDateInvalid();
        }

        var section = await provider.FindAsync(command.SectionId, cancellationToken).ConfigureAwait(false);
        await store.LockSectionAsync(section.Id, cancellationToken).ConfigureAwait(false);
        var sectionId = section.Id;
        var rows = section.IsGoodsRegister
            ? []
            : await entries.ListAsync(e => e.SectionId == sectionId && e.Year == year && e.PrintId == null && e.EntryDate <= to, cancellationToken).ConfigureAwait(false);
        var movements = section.IsGoodsRegister
            ? await goods.ListAsync(m => m.SectionId == sectionId && m.Year == year && m.PrintId == null && m.MovementDate <= to, cancellationToken).ConfigureAwait(false)
            : [];
        List<ItalianVatPrintLine> lines = [.. rows.Select(ItalianVatPrintLine.Of).Concat(movements.Select(ItalianVatPrintLine.Of)).OrderBy(l => l.Protocol)];
        if (lines.Count == 0)
        {
            throw ItalianVatRefusals.EmptyPrint();
        }

        var printed = await prints.ListAsync(p => p.SectionId == sectionId && p.Year == year, cancellationToken).ConfigureAwait(false);
        var previous = printed.MaxBy(p => p.LastProtocol);
        EnsureContiguous(lines, previous?.LastProtocol ?? 0);

        var pageFrom = (previous?.PageTo ?? 0) + 1;
        var pageTo = pageFrom + ((lines.Count - 1) / EntriesPerPage);
        var range = new ItalianVatPrintRange(year, lines.Min(l => l.Date), to, lines[0].Protocol, lines[^1].Protocol, lines.Count, pageFrom, pageTo);
        var totals = new ItalianVatPrintTotals(
            lines.Sum(l => l.Taxable),
            lines.Sum(l => l.Vat),
            lines.Sum(l => l.DeductibleVat),
            ItalianVatContentHash.Compute(lines));
        var print = new ItalianVatRegisterPrint(section, range, totals, clock.UtcNow, currentUser.UserId);
        await prints.AddAsync(print, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        foreach (var row in rows)
        {
            row.AttachPrint(print.Id);
            entries.Update(row);
        }

        foreach (var movement in movements)
        {
            movement.AttachPrint(print.Id);
            goods.Update(movement);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ItalianVatRegisterPrintDto>(print);
    }
}
