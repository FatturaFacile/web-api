// <copyright file="SavePerimeterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="SavePerimeterCommand"/>.</summary>
/// <param name="perimeters">The perimeters.</param>
/// <param name="directory">The directory.</param>
/// <param name="views">The views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SavePerimeterCommandHandler(IRepository<GroupPerimeter> perimeters, ConsolidationTenantDirectory directory, PerimeterViews views, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<SavePerimeterCommand, PerimeterDto>
{
    /// <inheritdoc/>
    public Task<PerimeterDto> Handle(SavePerimeterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static (Guid Holding, string Currency, string Standard, int Year, DateOnly Start, DateOnly End, decimal Fx, decimal InTransit) Figures(GroupPerimeter p) =>
        (p.HoldingTenantId, p.PresentationCurrency, p.AccountingStandard, p.FiscalYear, p.PeriodStart, p.PeriodEnd, p.FxTolerance, p.InTransitTolerance);

    private static void Apply(SavePerimeterCommand request, GroupPerimeter perimeter)
    {
        perimeter.Code = request.Code.Or(perimeter.Code)!;
        perimeter.Name = request.Name.Or(perimeter.Name)!;
        perimeter.HoldingTenantId = request.HoldingTenantId.Or(fallback: null) ?? perimeter.HoldingTenantId;
        perimeter.PresentationCurrency = request.PresentationCurrency.Or(perimeter.PresentationCurrency)!;
        perimeter.AccountingStandard = request.AccountingStandard.Or(perimeter.AccountingStandard)!;
        perimeter.FiscalYear = request.FiscalYear.Or(fallback: null) ?? perimeter.FiscalYear;
        perimeter.PeriodStart = request.PeriodStart.Or(fallback: null) ?? perimeter.PeriodStart;
        perimeter.PeriodEnd = request.PeriodEnd.Or(fallback: null) ?? perimeter.PeriodEnd;
        perimeter.FxTolerance = request.FxTolerance.Or(fallback: null) ?? perimeter.FxTolerance;
        perimeter.InTransitTolerance = request.InTransitTolerance.Or(fallback: null) ?? perimeter.InTransitTolerance;
    }

    private async Task<PerimeterDto> HandleCoreAsync(SavePerimeterCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await views.RequireOpenAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var perimeter = existing ?? new GroupPerimeter { HoldingTenantId = directory.ActiveTenantId!.Value };
        var before = Figures(perimeter);
        Apply(request, perimeter);
        await EnsureValidAsync(request, perimeter, cancellationToken).ConfigureAwait(false);

        if (existing is null)
        {
            await perimeters.AddAsync(perimeter, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            if (before != Figures(perimeter))
            {
                PerimeterViews.Invalidate(perimeter);
            }

            perimeters.Update(perimeter);
        }

        var action = existing is null ? "perimeter_created" : "perimeter_updated";
        await auditor.RecordAsync(perimeter.Id, action, new { code = perimeter.Code }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(perimeter, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureValidAsync(SavePerimeterCommand request, GroupPerimeter perimeter, CancellationToken cancellationToken)
    {
        if (perimeter.PeriodEnd < perimeter.PeriodStart)
        {
            throw RequestValidationException.ForField("period_end", "The period end field must be a date after or equal to period start.");
        }

        var own = perimeter.Id;
        var code = perimeter.Code;
        if (await perimeters.AnyAsync(p => p.Code == code && p.Id != own, cancellationToken).ConfigureAwait(false))
        {
            throw GroupConsolidationErrors.PerimeterCodeTaken();
        }

        if (request.HoldingTenantId.Or(fallback: null) is { } holding && !await directory.IsAccessibleAsync(holding, cancellationToken).ConfigureAwait(false))
        {
            throw GroupConsolidationErrors.CompanyNotFound();
        }
    }
}
