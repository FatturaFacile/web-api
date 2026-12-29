// <copyright file="ProposeMrnLotsOnImportAcceptedHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs;
using FatturaFacile.Domain.BondedWarehouses;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Turns the items of an accepted customs import declaration into MRN lot proposals, and registers them at once when the
/// installation opted in and nothing is left to decide.
/// </summary>
/// <param name="declarations">The customs declarations.</param>
/// <param name="items">The declaration items.</param>
/// <param name="authorizations">The authorizations.</param>
/// <param name="proposals">The proposals.</param>
/// <param name="confirmer">The proposal confirmer.</param>
/// <param name="options">The module settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="logger">The logger.</param>
public sealed partial class ProposeMrnLotsOnImportAcceptedHandler(
    IRepository<CustomsDeclaration> declarations,
    IRepository<CustomsDeclarationItem> items,
    IRepository<CustomsWarehouseAuthorization> authorizations,
    IRepository<BondedMrnLotProposal> proposals,
    MrnProposalConfirmer confirmer,
    IOptions<BondedWarehousesOptions> options,
    IUnitOfWork unitOfWork,
    IPublisher publisher,
    ILogger<ProposeMrnLotsOnImportAcceptedHandler> logger)
    : INotificationHandler<CustomsImportDeclarationAcceptedNotification>
{
    /// <inheritdoc/>
    public Task Handle(CustomsImportDeclarationAcceptedNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notification);
        return HandleCoreAsync(notification, cancellationToken);
    }

    private static bool IsComplete(BondedMrnLotProposal proposal)
    {
        object?[] required = [proposal.SuggestedAuthorizationId, proposal.ProductId, string.IsNullOrEmpty(proposal.CountryOfOrigin) ? null : proposal.CountryOfOrigin];
        return proposal.SuggestedQuantity > 0m && Array.TrueForAll(required, value => value is not null);
    }

    [LoggerMessage(EventId = 35301, Level = LogLevel.Error, Message = "MRN lot proposals could not be raised for the customs declaration {DeclarationId}")]
    private static partial void LogFailure(ILogger logger, Exception exception, Guid declarationId);

    private async Task HandleCoreAsync(CustomsImportDeclarationAcceptedNotification notification, CancellationToken cancellationToken)
    {
        // Customs already accepted the declaration: a failure here must not fail its submission.
        try
        {
            await ProposeAsync(notification, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogFailure(logger, exception, notification.DeclarationId);
        }
    }

    private async Task ProposeAsync(CustomsImportDeclarationAcceptedNotification notification, CancellationToken cancellationToken)
    {
        var declaration = await declarations.GetByIdAsync(notification.DeclarationId, cancellationToken).ConfigureAwait(false);
        if (declaration is null
            || !string.Equals(declaration.DeclarationType, CustomsDeclarationTypes.Import, StringComparison.Ordinal)
            || !string.Equals(declaration.Status, CustomsDeclarationStatuses.Accepted, StringComparison.Ordinal)
            || string.IsNullOrEmpty(declaration.Mrn))
        {
            return;
        }

        var entryDate = declaration.AcceptedAt is { } accepted ? DateOnly.FromDateTime(accepted) : declaration.DeclaredOn;
        if (entryDate is not { } day)
        {
            return;
        }

        var usable = (await authorizations.ListAsync(a => a.RegimeType != BondedWarehouseVocabulary.VatDepot, cancellationToken).ConfigureAwait(false))
            .Where(a => a.IsUsableOn(day))
            .ToList();
        if (usable.Count == 0)
        {
            return;
        }

        var lines = await items.ListAsync(i => i.DeclarationId == declaration.Id, cancellationToken).ConfigureAwait(false);
        var created = new List<BondedMrnLotProposal>();
        foreach (var item in lines.OrderBy(i => i.LineNumber))
        {
            if (await proposals.AnyAsync(p => p.CustomsDeclarationItemId == item.Id, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            var proposal = new BondedMrnLotProposal
            {
                CustomsDeclarationId = declaration.Id,
                CustomsDeclarationItemId = item.Id,
                Trigger = notification.Trigger,
                Mrn = declaration.Mrn,
                MrnItemNumber = item.LineNumber,
                ProductId = item.ProductId,
                TaricHsCode = item.CommodityCode,
                CountryOfOrigin = item.OriginCountry,
                PreferentialOrigin = item.Preference,
                SuggestedQuantity = item.AdditionalUnit > 0m ? item.AdditionalUnit : null,
                NetWeightKg = item.NetMass,
                GrossWeightKg = item.GrossMass,
                CustomsStatisticalValue = item.StatisticalValue,
                DutyRatePercent = item.DutyRate,
                EntryDate = day,
                SuggestedAuthorizationId = usable.Count == 1 ? usable[0].Id : null,
            };
            await proposals.AddAsync(proposal, cancellationToken).ConfigureAwait(false);
            created.Add(proposal);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        foreach (var proposal in created)
        {
            await AutoRegisterAsync(proposal, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task AutoRegisterAsync(BondedMrnLotProposal proposal, CancellationToken cancellationToken)
    {
        var settings = options.Value;
        if (!settings.AutoRegisterFromCustoms || settings.AutoRegisterVatRatePercent is not { } vatRate || !IsComplete(proposal))
        {
            return;
        }

        BondedMrnLot? lot = null;
        try
        {
            lot = await confirmer.ConfirmAsync(
                proposal,
                new ProposalOverrides(
                    proposal.SuggestedAuthorizationId,
                    vatRate,
                    DutyRatePercent: null,
                    ProductId: null,
                    Quantity: null,
                    UnitOfMeasure: null,
                    CountryOfOrigin: null,
                    WmsLotId: null),
                cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            // Every rule is checked before anything changes, so only the reason is recorded.
            proposal.FailureReason = exception.Code;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (lot is not null)
        {
            await publisher.Publish(new BondedMrnLotRegisteredNotification(lot.Id, lot.AuthorizationId, lot.MrnNumber, lot.CguEngagedAmount), cancellationToken).ConfigureAwait(false);
        }
    }
}
