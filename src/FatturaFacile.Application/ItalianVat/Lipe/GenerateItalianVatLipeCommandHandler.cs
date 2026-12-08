// <copyright file="GenerateItalianVatLipeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Gathers the final settlements of the quarter, builds the file, checks it and reconciles it with the ledger.
/// </summary>
/// <param name="communications">The ItalianVatLipeCommunication repository.</param>
/// <param name="settlements">The VatSettlement repository.</param>
/// <param name="settings">The VatTaxSetting repository.</param>
/// <param name="tenants">The Tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateItalianVatLipeCommandHandler(
    IRepository<ItalianVatLipeCommunication> communications,
    IRepository<VatSettlement> settlements,
    IRepository<VatTaxSetting> settings,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    ItalianVatLipeReconciler reconciler,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateItalianVatLipeCommand, ItalianVatLipeDto>
{
    private const string Italy = "IT";

    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(GenerateItalianVatLipeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(GenerateItalianVatLipeCommand command, CancellationToken cancellationToken)
    {
        var year = command.Year!.Value;
        var quarter = command.Quarter!.Value;
        var found = await communications.ListAsync(c => c.Year == year && c.Quarter == quarter, cancellationToken).ConfigureAwait(false);
        var existing = found.Count == 0 ? null : found[0];
        if (existing is not null && string.Equals(existing.Status, ItalianVatLipeStatuses.Transmitted, StringComparison.Ordinal))
        {
            throw ItalianVatRefusals.LipeTransmitted(year, quarter);
        }

        var covering = await CoveringAsync(year, quarter, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? new VatTaxSetting();
        List<ItalianVatLipeModuleData> modules = [.. covering.Select(s => ItalianVatLipeDataFactory.Create(s, tenant ?? throw ItalianVatRefusals.LipeVatNumber(), setting))];

        var xml = ItalianVatLipeXmlBuilder.Build(modules);
        List<string> errors = [.. ItalianVatLipeSchema.Errors(xml), .. ItalianVatLipeIdentifierValidator.Errors(modules[0])];
        var reconciliation = await reconciler.ReconcileAsync(covering, cancellationToken).ConfigureAwait(false);

        var communication = existing ?? new ItalianVatLipeCommunication(year, quarter);
        communication.Rebuild(new ItalianVatLipeContent(
            errors.Count == 0 ? ItalianVatLipeStatuses.Validated : ItalianVatLipeStatuses.Draft,
            ItalianVatJson.Write(covering.Select(s => s.Id).ToList()),
            ItalianVatJson.Write(ItalianVatLipeCalculator.Totals(covering)),
            ItalianVatLipeXmlBuilder.FileName(modules[0].TaxCode, quarter),
            xml,
            ItalianVatJson.Write(errors)));
        communication.Reconcile(reconciliation.Status, ItalianVatJson.Write(reconciliation));

        if (existing is null)
        {
            await communications.AddAsync(communication, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            communications.Update(communication);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }

    private async Task<IReadOnlyList<VatSettlement>> CoveringAsync(int year, int quarter, CancellationToken cancellationToken)
    {
        var from = new DateOnly(year, ((quarter - 1) * 3) + 1, 1);
        var to = from.AddMonths(3).AddDays(-1);
        List<string> final = [VatSettlementStatuses.Posted, VatSettlementStatuses.Paid];
        var found = await settlements
            .ListAsync(
                s => s.Country == Italy && final.Contains(s.Status) && s.PeriodFrom >= from && s.PeriodFrom <= to,
                cancellationToken)
            .ConfigureAwait(false);
        return ItalianVatLipeCalculator.Covering(found, year, quarter);
    }
}
