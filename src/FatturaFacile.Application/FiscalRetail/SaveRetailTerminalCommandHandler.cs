// <copyright file="SaveRetailTerminalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="SaveRetailTerminalCommand"/>.</summary>
/// <param name="terminals">The tills.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="priceLists">The price lists.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The current tenant.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveRetailTerminalCommandHandler(
    IRepository<PosTerminal> terminals,
    IRepository<Warehouse> warehouses,
    IRepository<PriceList> priceLists,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveRetailTerminalCommand, RetailTerminalDto>
{
    /// <inheritdoc/>
    public Task<RetailTerminalDto> Handle(SaveRetailTerminalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static FieldRuleViolationException Unknown(string field) =>
        new("pos_reference_not_found", field, "The selected record does not exist.");

    private async Task<RetailTerminalDto> HandleCoreAsync(SaveRetailTerminalCommand request, CancellationToken cancellationToken)
    {
        var terminal = request.Id is { } id
            ? await terminals.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PosTerminal), id)
            : new PosTerminal();
        var code = request.TerminalCode?.Trim() is { Length: > 0 } sent ? sent : terminal.TerminalCode;
        if (await terminals.AnyAsync(t => t.TerminalCode == code && t.Id != terminal.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException("pos_terminal_code_taken", "terminal_code", "The terminal code is already in use.");
        }

        if (request.WarehouseId is { } warehouse && !await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("warehouse_id");
        }

        if (request.PriceListId is { } list && !await priceLists.AnyAsync(l => l.Id == list, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("price_list_id");
        }

        terminal.TerminalCode = code;
        terminal.Name = request.Name?.Trim() is { Length: > 0 } name ? name : terminal.Name;
        terminal.Channel = request.Channel ?? terminal.Channel;
        terminal.BranchName = request.Sends(nameof(request.BranchName)) ? request.BranchName : terminal.BranchName;
        terminal.WarehouseId = request.Sends(nameof(request.WarehouseId)) ? request.WarehouseId : terminal.WarehouseId;
        terminal.PriceListId = request.Sends(nameof(request.PriceListId)) ? request.PriceListId : terminal.PriceListId;
        terminal.HardwareSerial = request.Sends(nameof(request.HardwareSerial)) ? request.HardwareSerial : terminal.HardwareSerial;
        terminal.RtSerialNumber = request.Sends(nameof(request.RtSerialNumber)) ? request.RtSerialNumber : terminal.RtSerialNumber;
        terminal.FiscalPrinterModel = request.Sends(nameof(request.FiscalPrinterModel)) ? request.FiscalPrinterModel : terminal.FiscalPrinterModel;
        terminal.PaymentTerminalProvider = request.Sends(nameof(request.PaymentTerminalProvider)) ? request.PaymentTerminalProvider : terminal.PaymentTerminalProvider;
        if (request.Sends(nameof(request.PaymentMethods)))
        {
            terminal.PaymentMethods = request.PaymentMethods is { Count: > 0 } methods ? string.Join(',', methods.Distinct(StringComparer.Ordinal)) : null;
        }

        terminal.OfflineEnabled = request.OfflineEnabled ?? terminal.OfflineEnabled;
        terminal.ReceiptPrefix = request.Sends(nameof(request.ReceiptPrefix)) ? request.ReceiptPrefix : terminal.ReceiptPrefix;
        terminal.IsActive = request.IsActive ?? terminal.IsActive;
        if (request.Id is null)
        {
            // The jurisdiction is fixed at registration: the documents and numbering of a till depend on it.
            var tenant = await tenants.GetByIdAsync(tenantProvider.TenantId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
            var swiss = string.Equals(tenant?.DefaultCurrency, "CHF", StringComparison.OrdinalIgnoreCase);
            terminal.Jurisdiction = request.Jurisdiction ?? (swiss ? PosJurisdictions.Switzerland : PosJurisdictions.Italy);
            await terminals.AddAsync(terminal, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<RetailTerminalDto>(terminal);
    }
}
