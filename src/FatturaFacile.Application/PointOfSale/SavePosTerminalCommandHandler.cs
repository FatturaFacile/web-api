// <copyright file="SavePosTerminalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="SavePosTerminalCommand"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="companies">The companies.</param>
/// <param name="priceLists">The price lists.</param>
/// <param name="fiscalDevices">The fiscal devices.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePosTerminalCommandHandler(IRepository<PosTerminal> terminals, IRepository<Warehouse> warehouses, IRepository<Company> companies, IRepository<PriceList> priceLists, IRepository<FiscalPrinterDevice> fiscalDevices, PosPresenter presenter, IUnitOfWork unitOfWork) : IRequestHandler<SavePosTerminalCommand, PosTerminalDto>
{
    /// <inheritdoc/>
    public Task<PosTerminalDto> Handle(SavePosTerminalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException Unknown(string field) =>
        new("pos_reference_not_found", field, "The selected record does not exist.");

    private async Task<PosTerminalDto> HandleCoreAsync(SavePosTerminalCommand request, CancellationToken cancellationToken)
    {
        var terminal = request.Id is { } id
            ? await terminals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PosTerminal), id)
            : new PosTerminal();

        await CheckAsync(request, terminal.Id, cancellationToken).ConfigureAwait(false);
        terminal.TerminalCode = request.TerminalCode?.Trim() ?? terminal.TerminalCode;
        terminal.Name = request.Name?.Trim() ?? terminal.Name;
        terminal.WarehouseId = request.WarehouseId ?? terminal.WarehouseId;
        terminal.OfflineEnabled = request.AllowOfflineMode ?? terminal.OfflineEnabled;
        terminal.Jurisdiction = request.Jurisdiction ?? terminal.Jurisdiction;
        terminal.IsActive = request.IsActive ?? terminal.IsActive;
        terminal.LegalEntityId = request.HasLegalEntityId ? request.LegalEntityId : terminal.LegalEntityId;
        terminal.PriceListId = request.HasDefaultPriceListId ? request.DefaultPriceListId : terminal.PriceListId;
        terminal.FiscalDeviceId = request.HasFiscalDeviceId ? request.FiscalDeviceId : terminal.FiscalDeviceId;
        terminal.SettingsJson = request.HasSettings ? PosTerminalSettings.Serialize(request.Settings) : terminal.SettingsJson;
        if (request.Id is null)
        {
            await terminals.AddAsync(terminal, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.TerminalAsync(terminal, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckAsync(SavePosTerminalCommand request, Guid terminalId, CancellationToken cancellationToken)
    {
        if (request.TerminalCode?.Trim() is { Length: > 0 } code
            && await terminals.AnyAsync(t => t.TerminalCode == code && t.Id != terminalId, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_terminal_code_taken", "terminal_code", "The terminal code is already in use.");
        }

        if (request.WarehouseId is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("warehouse_id");
        }

        if (request.LegalEntityId is { } company && !await companies.AnyAsync(c => c.Id == company, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("legal_entity_id");
        }

        if (request.DefaultPriceListId is { } list && !await priceLists.AnyAsync(l => l.Id == list, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("default_price_list_id");
        }

        if (request.FiscalDeviceId is { } device && !await fiscalDevices.AnyAsync(d => d.Id == device, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("fiscal_device_id");
        }
    }
}
