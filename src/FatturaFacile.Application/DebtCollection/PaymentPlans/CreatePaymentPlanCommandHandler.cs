// <copyright file="CreatePaymentPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.PaymentPlans;

/// <summary>Handles <see cref="CreatePaymentPlanCommand"/>.</summary>
/// <param name="plans">The payment plans.</param>
/// <param name="contacts">The customers.</param>
/// <param name="history">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="reader">The payment plan reader.</param>
public sealed class CreatePaymentPlanCommandHandler(
    IRepository<DunningPaymentPlan> plans,
    IRepository<Contact> contacts,
    DunningHistory history,
    IUnitOfWork unitOfWork,
    PaymentPlanReader reader)
    : IRequestHandler<CreatePaymentPlanCommand, PaymentPlanDto>
{
    /// <inheritdoc/>
    public Task<PaymentPlanDto> Handle(CreatePaymentPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentPlanDto> HandleCoreAsync(CreatePaymentPlanCommand request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId.Value!.Value;
        var total = InterestCalculator.Round2(request.TotalAmount.Value!.Value);
        var installments = (request.Installments.Value ?? [])
            .Select(i => new PlanInstallmentDto(i.DueDate.Value!.Value, InterestCalculator.Round2(i.Amount.Value!.Value)))
            .ToList();
        if (installments.Count > 0 && installments.Sum(i => i.Amount) != total)
        {
            throw DebtLegalErrors.PlanInvalidSchedule();
        }

        if (await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw DebtCollectionErrors.CustomerNotFound();
        }

        var plan = new DunningPaymentPlan
        {
            CustomerId = customerId,
            Currency = request.Currency.Value!.ToUpperInvariant(),
            TotalAmount = total,
            StartDate = request.StartDate.Value!.Value,
            EndDate = request.EndDate.Value!.Value,
            Status = DunningPlanStatuses.Active,
            ReceivableItemIds = DunningJson.Write(ClmValidation.ParseUuids(request.ReceivableItemIds.Value)),
            Installments = DunningJson.Write(installments),
            Notes = request.Notes.Value,
        };
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["end_date"] = plan.EndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) };
        await history
            .RecordAsync(new DunningHistoryEntry(customerId, "plan_created", "payment_plan", plan.Id, Level: null, total, plan.Currency, details), cancellationToken)
            .ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.PresentAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
