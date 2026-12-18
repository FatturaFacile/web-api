// <copyright file="UpsertBillingContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Handles <see cref="UpsertBillingContractCommand"/>: a project has at most one contract. The first call creates it as a draft;
/// an update carries the version it read and is refused when the contract changed meanwhile or is closed. Fields that are not
/// sent keep their value; the currency, the jurisdiction and the value of the contract fall back to the project when never set.
/// </summary>
/// <param name="projects">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="book">The billing contracts.</param>
/// <param name="contracts">The contract store.</param>
/// <param name="rateCards">The rate cards.</param>
/// <param name="journal">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpsertBillingContractCommandHandler(
    ProjectBook projects,
    PrjAccess access,
    BillingBook book,
    IRepository<PrjBillingContract> contracts,
    IRepository<PrjRateCard> rateCards,
    PrjJournal journal,
    IUnitOfWork unitOfWork) : IRequestHandler<UpsertBillingContractCommand, BillingContractDto>
{
    /// <inheritdoc/>
    public Task<BillingContractDto> Handle(UpsertBillingContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static T? Pick<T>(Optional<T?> sent, T? existing) => sent.HasValue ? sent.Value : existing;

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    private static Dictionary<string, object?> State(PrjBillingContract contract) => new(StringComparer.Ordinal)
    {
        ["billing_model"] = contract.BillingModel,
        ["fiscal_jurisdiction"] = contract.FiscalJurisdiction,
        ["currency_code"] = contract.CurrencyCode,
        ["contract_total_value"] = contract.ContractTotalValue,
        ["advance_payment_percent"] = contract.AdvancePaymentPercent,
        ["advance_payment_amount"] = contract.AdvancePaymentAmount,
        ["retention_guarantee_percent"] = contract.RetentionGuaranteePercent,
        ["retention_release_rule"] = contract.RetentionReleaseRule,
        ["retention_release_date"] = contract.RetentionReleaseDate?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
        ["cap_amount"] = contract.CapAmount,
        ["markup_percent"] = contract.MarkupPercent,
        ["rate_card_id"] = contract.RateCardId,
    };

    private async Task<BillingContractDto> HandleCoreAsync(UpsertBillingContractCommand request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var contract = await book.FindAsync(project.Id, cancellationToken).ConfigureAwait(false);
        var isNew = contract is null;
        var before = contract is null ? null : State(contract);
        if (contract is not null)
        {
            if (request.ExpectedVersion.Value is not { } expected || expected != contract.Version)
            {
                throw BillingErrors.VersionConflict();
            }

            if (string.Equals(contract.BillingStatus, PrjBillingVocabulary.ContractClosed, StringComparison.Ordinal))
            {
                throw BillingErrors.ContractClosed();
            }
        }

        contract ??= new PrjBillingContract { ProjectId = project.Id, CustomerId = project.ContactId };
        var currency = (request.CurrencyCode.Value ?? (isNew ? null : contract.CurrencyCode) ?? (string.IsNullOrEmpty(project.Currency) ? "EUR" : project.Currency)).ToUpperInvariant();
        var jurisdiction = (request.FiscalJurisdiction.Value ?? (isNew ? null : contract.FiscalJurisdiction) ?? BillingRules.DefaultJurisdiction(currency)).ToUpperInvariant();
        var total = request.ContractTotalValue.Value ?? (isNew ? (decimal?)null : contract.ContractTotalValue) ?? project.ContractValue;
        var model = request.BillingModel.Value!;
        var releaseRule = Pick(request.RetentionReleaseRule, contract.RetentionReleaseRule) ?? PrjBillingVocabulary.ReleaseManual;
        var releaseDate = Pick(request.RetentionReleaseDate, contract.RetentionReleaseDate);
        var allowanceHours = Pick(request.PrepaidHoursAllowance, contract.PrepaidHoursAllowance) ?? 0m;
        var allowanceAmount = Pick(request.PrepaidAmountAllowance, contract.PrepaidAmountAllowance) ?? 0m;
        if (PrjBillingVocabulary.BillsProgress(model) && total <= 0m)
        {
            throw BillingErrors.ValueRequired();
        }

        if (string.Equals(model, PrjBillingVocabulary.PrepaidRetainer, StringComparison.Ordinal) && allowanceHours <= 0m && allowanceAmount <= 0m)
        {
            throw BillingErrors.RetainerAllowanceRequired();
        }

        if (string.Equals(releaseRule, PrjBillingVocabulary.ReleaseOnWarrantyExpiry, StringComparison.Ordinal) && releaseDate is null)
        {
            throw BillingErrors.WarrantyDateRequired();
        }

        var rateCardId = Pick(request.RateCardId, contract.RateCardId);
        if (rateCardId is { } cardId && !await rateCards.AnyAsync(c => c.Id == cardId, cancellationToken).ConfigureAwait(false))
        {
            throw BillingErrors.RateCardInvalid();
        }

        contract.BillingModel = model;
        contract.FiscalJurisdiction = jurisdiction;
        contract.CurrencyCode = currency;
        contract.ContractTotalValue = Round(total);
        contract.AdvancePaymentPercent = Round(Pick(request.AdvancePaymentPercent, contract.AdvancePaymentPercent) ?? 0m);
        contract.AdvancePaymentAmount = Round(Pick(request.AdvancePaymentAmount, contract.AdvancePaymentAmount) ?? 0m);
        contract.RetentionGuaranteePercent = Round(Pick(request.RetentionGuaranteePercent, contract.RetentionGuaranteePercent) ?? 0m);
        contract.RetentionReleaseRule = releaseRule;
        contract.RetentionReleaseDate = releaseDate;
        contract.CapAmount = Pick(request.CapAmount, contract.CapAmount) is { } cap ? Round(cap) : null;
        contract.MarkupPercent = Round(Pick(request.MarkupPercent, contract.MarkupPercent) ?? 0m);
        contract.RateCardId = rateCardId;
        contract.PrepaidHoursAllowance = Round(allowanceHours);
        contract.PrepaidAmountAllowance = Round(allowanceAmount);
        contract.LowBalanceAlertThresholdPercent = Round(Pick(request.LowBalanceAlertThresholdPercent, contract.LowBalanceAlertThresholdPercent) ?? 10m);
        contract.Cig = Pick(request.Cig, contract.Cig);
        contract.Cup = Pick(request.Cup, contract.Cup);
        contract.ContractReference = Pick(request.ContractReference, contract.ContractReference);
        contract.ContractDate = Pick(request.ContractDate, contract.ContractDate);
        if (isNew)
        {
            contract.AssignCompany(project.CompanyId);
            await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            contract.Version++;
            contracts.Update(contract);
        }

        await journal.RecordAsync(
            project,
            isNew ? "billing_contract_created" : "billing_contract_updated",
            isNew ? $"Billing contract {contract.BillingModel} created" : "Billing contract updated",
            before,
            State(contract),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BillingContractDto.From(contract);
    }
}
