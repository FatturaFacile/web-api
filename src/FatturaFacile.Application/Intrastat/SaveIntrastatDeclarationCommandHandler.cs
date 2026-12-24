// <copyright file="SaveIntrastatDeclarationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="SaveIntrastatDeclarationCommand"/>: the reference number is unique in the company, the period has to exist in the
/// periodicity, and a validated declaration that is changed goes back to draft.
/// </summary>
/// <param name="store">The declarations.</param>
/// <param name="declarations">The declarations, to add one.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="company">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveIntrastatDeclarationCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatDeclaration> declarations,
    IntrastatDeclarationPresenter presenter,
    IntrastatCompany company,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveIntrastatDeclarationCommand, IntrastatDeclarationDto>
{
    /// <inheritdoc/>
    public Task<IntrastatDeclarationDto> Handle(SaveIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(IntrastatDeclaration declaration, SaveIntrastatDeclarationCommand request)
    {
        declaration.Year = request.Year.Or(declaration.Year) ?? declaration.Year;
        declaration.Periodicity = request.Periodicity.Or(declaration.Periodicity) ?? declaration.Periodicity;
        declaration.Period = request.Period.Or(declaration.Period) ?? declaration.Period;
        declaration.ContentCode = request.ContentCode.Or(declaration.ContentCode) ?? declaration.ContentCode;
        declaration.SpecialCaseCode = request.SpecialCaseCode.Or(declaration.SpecialCaseCode) ?? declaration.SpecialCaseCode;
        declaration.ObligatedVatNumber = request.ObligatedVatNumber.Or(declaration.ObligatedVatNumber);
        declaration.DelegateVatNumber = request.DelegateVatNumber.Or(declaration.DelegateVatNumber);
        declaration.IncludesStatisticalData = request.IncludesStatisticalData.Or(declaration.IncludesStatisticalData) ?? declaration.IncludesStatisticalData;
        declaration.HasAnnualFlowsAbove20Million = request.HasAnnualFlowsAbove20Million.Or(declaration.HasAnnualFlowsAbove20Million) ?? declaration.HasAnnualFlowsAbove20Million;
        declaration.Notes = request.Notes.Or(declaration.Notes);
    }

    private async Task<IntrastatDeclarationDto> HandleCoreAsync(SaveIntrastatDeclarationCommand request, CancellationToken cancellationToken)
    {
        var creating = request.Id is null;
        var declaration = request.Id is { } id
            ? await store.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false)
            : new IntrastatDeclaration { Flow = request.Flow.Or(IntrastatFlows.Sales) ?? IntrastatFlows.Sales };
        Apply(declaration, request);
        if (creating && declaration.ObligatedVatNumber is null)
        {
            declaration.ObligatedVatNumber = await company.VatNumberAsync(cancellationToken).ConfigureAwait(false);
        }

        var maxPeriod = IntrastatPeriodicities.MaxPeriod(declaration.Periodicity);
        if (declaration.Period > maxPeriod)
        {
            throw IntrastatErrors.PeriodOutOfRange(declaration.Periodicity, maxPeriod);
        }

        await AssignReferenceAsync(declaration, request, creating, cancellationToken).ConfigureAwait(false);
        if (creating)
        {
            await declarations.AddAsync(declaration, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            IntrastatDeclarationStore.ReopenIfValidated(declaration);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentWithLinesAsync(declaration, cancellationToken).ConfigureAwait(false);
    }

    private async Task AssignReferenceAsync(IntrastatDeclaration declaration, SaveIntrastatDeclarationCommand request, bool creating, CancellationToken cancellationToken)
    {
        if (request.ReferenceNumber is { HasValue: true, Value: { } number })
        {
            if (await store.IsReferenceTakenAsync(number, creating ? null : declaration.Id, cancellationToken).ConfigureAwait(false))
            {
                throw IntrastatErrors.ReferenceNumberTaken();
            }

            declaration.ReferenceNumber = number;
        }
        else if (creating)
        {
            declaration.ReferenceNumber = await store.NextReferenceNumberAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
