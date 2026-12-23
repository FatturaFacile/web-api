// <copyright file="GenerateIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="GenerateIntrastatDeclarationCommand"/>: a draft declaration with the lines of the period and the report of the generation.</summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to add one.</param>
/// <param name="lines">The lines, to add them.</param>
/// <param name="generator">The generator.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="company">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatDeclaration> declarations,
    IRepository<IntrastatDeclarationLine> lines,
    IntrastatGenerator generator,
    IntrastatDeclarationPresenter presenter,
    IntrastatCompany company,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GenerateIntrastatDeclarationCommand, IntrastatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<IntrastatDeclarationDto> Handle(GenerateIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntrastatDeclarationDto> HandleCoreAsync(GenerateIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var declaration = new IntrastatDeclaration
        {
            Flow = request.Flow.Value ?? IntrastatFlows.Sales,
            Year = request.Year.Value ?? 0,
            Periodicity = request.Periodicity.Value ?? IntrastatPeriodicities.Monthly,
            Period = request.Period.Value ?? 1,
            IncludesStatisticalData = request.IncludesStatisticalData.Value ?? false,
            HasAnnualFlowsAbove20Million = request.HasAnnualFlowsAbove20Million.Value ?? false,
        };
        var maxPeriod = IntrastatPeriodicities.MaxPeriod(declaration.Periodicity);
        if (declaration.Period > maxPeriod)
        {
            throw IntrastatErrors.PeriodOutOfRange(declaration.Periodicity, maxPeriod);
        }

        declaration.ObligatedVatNumber = await company.VatNumberAsync(cancellationToken).ConfigureAwait(false);
        declaration.ReferenceNumber = await store.NextReferenceNumberAsync(cancellationToken).ConfigureAwait(false);
        var generation = await generator.GenerateAsync(declaration, request.UnclassifiedAs.Value, request.Defaults, cancellationToken).ConfigureAwait(false);
        declaration.GenerationReport = IntrastatJson.Write(generation.Report);
        await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        foreach (var line in generation.Lines)
        {
            line.DeclarationId = declaration.Id;
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentWithLinesAsync(declaration, cancellationToken).ConfigureAwait(false);
    }
}
