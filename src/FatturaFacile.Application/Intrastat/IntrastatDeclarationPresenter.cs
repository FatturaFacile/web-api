// <copyright file="IntrastatDeclarationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Builds the declarations and the lines the API returns.</summary>
/// <param name="store">The declarations and the lines.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntrastatDeclarationPresenter(IntrastatDeclarationStore store, IMapper mapper)
{
    /// <summary>Presents a declaration without its lines.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>What is returned.</returns>
    public IntrastatDeclarationDto Present(IntrastatDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return mapper.Map<IntrastatDeclarationDto>(declaration);
    }

    /// <summary>Presents a declaration with its lines and the total of each section.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is returned.</returns>
    public Task<IntrastatDeclarationDto> PresentWithLinesAsync(IntrastatDeclaration declaration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return PresentWithLinesCoreAsync(declaration, cancellationToken);
    }

    /// <summary>Presents a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>What is returned.</returns>
    public IntrastatLineDto PresentLine(IntrastatDeclarationLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return mapper.Map<IntrastatLineDto>(line);
    }

    private static IntrastatSectionDto Section(int number, IReadOnlyList<IntrastatDeclarationLine> lines)
    {
        var ofSection = lines.Where(l => l.Section == number).ToList();
        var total = ofSection.Sum(l => number == IntrastatSections.GoodsCorrections && string.Equals(l.Sign, "-", StringComparison.Ordinal) ? -(l.AmountEur ?? 0) : l.AmountEur ?? 0);
        return new IntrastatSectionDto(number, ofSection.Count, total);
    }

    private async Task<IntrastatDeclarationDto> PresentWithLinesCoreAsync(IntrastatDeclaration declaration, CancellationToken cancellationToken)
    {
        var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntrastatDeclarationDto>(declaration) with
        {
            Sections = [.. IntrastatSections.All.Select(s => Section(s, lines))],
            Lines = [.. lines.Select(mapper.Map<IntrastatLineDto>)],
        };
    }
}
