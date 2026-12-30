// <copyright file="RegisterVarroaTreatmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="RegisterVarroaTreatmentCommand"/>.
/// </summary>
/// <param name="treatments">The treatments.</param>
/// <param name="apiaries">The apiaries.</param>
/// <param name="hives">The hives.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterVarroaTreatmentCommandHandler(
    IRepository<VarroaTreatment> treatments,
    IRepository<Apiary> apiaries,
    IRepository<Hive> hives,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RegisterVarroaTreatmentCommand, VarroaTreatmentDto>
{
    /// <inheritdoc/>
    public Task<VarroaTreatmentDto> Handle(RegisterVarroaTreatmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<VarroaTreatmentDto> HandleCoreAsync(RegisterVarroaTreatmentCommand request, CancellationToken cancellationToken)
    {
        var apiaryId = request.ApiaryId!.Value;
        var apiary = await apiaries.GetByIdAsync(apiaryId, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.UnknownApiary();
        var wholeApiary = request.WholeApiary ?? true;
        var hiveIds = (request.HiveIds ?? []).OfType<Guid>().Distinct().ToList();

        if (!wholeApiary)
        {
            await EnsureHivesAsync(apiaryId, hiveIds, cancellationToken).ConfigureAwait(false);
        }

        var product = request.Product!;
        var (_, substance, defaultDays) = BeekeepingVocabulary.TreatmentProducts.First(p => string.Equals(p.Product, product, StringComparison.Ordinal));
        var date = request.TreatmentDate!.Value;
        var days = request.WithdrawalDays ?? defaultDays;
        var treatment = new VarroaTreatment
        {
            ApiaryId = apiaryId,
            WholeApiary = wholeApiary,
            HiveIdsJson = wholeApiary ? null : BeekeepingJson.WriteStrings([.. hiveIds.Select(id => id.ToString())]),
            TreatmentDate = date,
            TreatmentEndDate = request.TreatmentEndDate,
            Product = product,
            ActiveSubstance = request.ActiveSubstance ?? substance,
            CommercialName = request.CommercialName,
            DrugBatch = request.DrugBatch,
            PrescriptionRef = request.PrescriptionRef,
            Veterinarian = request.Veterinarian,
            Dosage = request.Dosage,
            ApplicationMethod = request.ApplicationMethod,
            WithdrawalDays = days,
            WithdrawalEndDate = date.AddDays(days),
            Notes = request.Notes,
        };
        await treatments.AddAsync(treatment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return VarroaTreatmentViews.Create(treatment, apiary, DateOnly.FromDateTime(clock.UtcNow));
    }

    private async Task EnsureHivesAsync(Guid apiaryId, List<Guid> hiveIds, CancellationToken cancellationToken)
    {
        if (hiveIds.Count == 0)
        {
            throw BeekeepingErrors.TreatmentHivesRequired();
        }

        var known = await hives.ListAsync(h => hiveIds.Contains(h.Id), cancellationToken).ConfigureAwait(false);
        if (known.Count != hiveIds.Count)
        {
            throw BeekeepingErrors.UnknownHive();
        }

        if (known.Any(h => h.ApiaryId != apiaryId))
        {
            throw BeekeepingErrors.TreatmentHiveOutsideApiary();
        }
    }
}
