// <copyright file="NewControlPlanVersionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Handles <see cref="NewControlPlanVersionCommand"/>.</summary>
/// <param name="book">The plan book.</param>
/// <param name="plans">The plans.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NewControlPlanVersionCommandHandler(ControlPlanBook book, IRepository<QualityControlPlan> plans, IUnitOfWork unitOfWork) : IRequestHandler<NewControlPlanVersionCommand, ControlPlanDto>
{
    /// <inheritdoc />
    public Task<ControlPlanDto> Handle(NewControlPlanVersionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ControlPlanDto> HandleCoreAsync(NewControlPlanVersionCommand request, CancellationToken cancellationToken)
    {
        var source = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var versions = await plans.ListAsync(x => x.Code == source.Code, cancellationToken).ConfigureAwait(false);
        var copy = new QualityControlPlan
        {
            Code = source.Code,
            Name = source.Name,
            Version = versions.Max(x => x.Version) + 1,
            ProductId = source.ProductId,
            ProductCategoryId = source.ProductCategoryId,
            TriggerStage = source.TriggerStage,
            SamplingMethod = source.SamplingMethod,
            SamplingEveryN = source.SamplingEveryN,
            Aql = source.Aql,
            InspectionLevel = source.InspectionLevel,
            IsMandatory = source.IsMandatory,
            Instructions = source.Instructions,
        };
        copy.EnsureIdentity();
        foreach (var previous in versions)
        {
            previous.IsActive = false;
            plans.Update(previous);
        }

        await plans.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        var lines = (await book.ParametersAsync(source.Id, cancellationToken).ConfigureAwait(false))
            .Select(x => new ControlPlanParameterLine
            {
                Sequence = new Optional<int?>(x.Sequence),
                Name = new Optional<string?>(x.Name),
                CheckType = new Optional<string?>(x.CheckType),
                NominalValue = new Optional<decimal?>(x.NominalValue),
                LowerLimit = new Optional<decimal?>(x.LowerLimit),
                UpperLimit = new Optional<decimal?>(x.UpperLimit),
                Unit = new Optional<string?>(x.Unit),
                IsCritical = new Optional<bool?>(x.IsCritical),
                InstrumentType = new Optional<string?>(x.InstrumentType),
            })
            .ToList();
        var added = await book.AddParametersAsync(copy, lines, cancellationToken).ConfigureAwait(false);
        await book.AuditAsync("QI_CONTROL_PLAN_VERSIONED", copy, cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(copy, added);
    }
}
