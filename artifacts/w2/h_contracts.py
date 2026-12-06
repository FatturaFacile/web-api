CLASSES = [
    dict(name="SupplierContractListing", ns="Contracts", doc="The columns of the supplier contract list that the grid protocol can filter and sort.", static=True,
         usings=["FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying"],
         body="""
    /// <summary>
    /// Gets the columns of the supplier contract list.
    /// </summary>
    public static GridColumnMap<SupplierContract> Columns { get; } = new GridColumnMap<SupplierContract>()
        .Add("id", e => e.Id)
        .Add("supplier_id", e => e.SupplierId)
        .Add("contract_number", e => e.ContractNumber)
        .Add("title", e => e.Title)
        .Add("contract_type", e => e.ContractType)
        .Add("status", e => e.Status)
        .Add("starts_at", e => e.StartsAt)
        .Add("ends_at", e => e.EndsAt)
        .Add("total_committed_amount", e => e.TotalCommittedAmount)
        .Add("consumed_amount", e => e.ConsumedAmount)
        .Add("currency", e => e.Currency);
"""),
    dict(name="ContractCallOffLineInput", ns="Contracts", doc="A line of a call-off request.",
         record="/// <param name=\"SupplierContractLineId\">The agreement line to call off.</param>\n/// <param name=\"QuantityOrdered\">The quantity to order.</param>\n/// <param name=\"ExpectedDeliveryDate\">The expected delivery date of the line.</param>\npublic sealed record ContractCallOffLineInput(Guid? SupplierContractLineId, decimal? QuantityOrdered, DateOnly? ExpectedDeliveryDate);\n"),
    dict(name="CallOffContractCommand", ns="Contracts", doc="Calls off a framework agreement: creates a draft purchase order at the agreed prices (\"POST /api/v1/procurement/contracts/{id}/call-offs\").",
         usings=["FatturaFacile.Application.Messaging"],
         record="""/// <param name="Id">The identifier of the agreement.</param>
public sealed record CallOffContractCommand(Guid Id) : ICommand<CallOffResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the order date (today when absent).
    /// </summary>
    public Optional<DateOnly?> OrderDate { get; init; }

    /// <summary>
    /// Gets the expected delivery date (required).
    /// </summary>
    public Optional<DateOnly?> ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the cost center of the order.
    /// </summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>
    /// Gets the project of the order.
    /// </summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>
    /// Gets the notes of the order.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the lines to call off (required, at least one).
    /// </summary>
    public Optional<IReadOnlyList<ContractCallOffLineInput>?> Lines { get; init; }
}
"""),
    dict(name="CallOffContractCommandValidator", ns="Contracts", base="AbstractValidator<CallOffContractCommand>", doc="Validates <see cref=\"CallOffContractCommand\"/> with the rules of the Laravel form request.",
         usings=["System.Globalization", "FatturaFacile.Application.Sales.BoundedContext", "FluentValidation"],
         body="""
    /// <summary>
    /// Initializes a new instance of the <see cref="CallOffContractCommandValidator"/> class.
    /// </summary>
    public CallOffContractCommandValidator()
    {
        _ = RuleFor(c => c.ExpectedDeliveryDate.Value).NotNull().WithMessage(SbcRules.Required("expected_delivery_date")).OverridePropertyName("expected_delivery_date");
        this.OptionalText(c => c.Notes.Value, "notes", 2000);
        _ = RuleFor(c => c.Lines.Value).NotNull().WithMessage(SbcRules.Required("lines")).OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value)
            .Must(lines => lines!.Count > 0)
            .WithMessage("The lines field must have at least 1 items.")
            .When(c => c.Lines.Value is not null)
            .OverridePropertyName("lines");
        _ = RuleFor(c => c.Lines.Value).Custom((lines, context) =>
        {
            for (var index = 0; index < (lines?.Count ?? 0); index++)
            {
                var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
                var line = lines![index];
                if (line.SupplierContractLineId is null)
                {
                    context.AddFailure(key + ".supplier_contract_line_id", SbcRules.Required(key + ".supplier_contract_line_id"));
                }

                if (line.QuantityOrdered is null)
                {
                    context.AddFailure(key + ".quantity_ordered", SbcRules.Required(key + ".quantity_ordered"));
                }
                else if (line.QuantityOrdered <= 0m)
                {
                    context.AddFailure(key + ".quantity_ordered", "The " + (key + ".quantity_ordered").Replace('_', ' ') + " field must be greater than 0.");
                }
            }
        });
    }
"""),
    dict(name="ContractBalanceService", ns="Contracts", doc="Computes the balance of a framework agreement (Laravel \"BlanketAgreementBalanceService\"): the ceiling against what is ordered, received and invoiced, the minimum spend and the alerts.",
         usings=["FatturaFacile.Application.Buying.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IBuyingFigures", "figures"), ("IRepository<SupplierContractLine>", "contractLines")],
         body="""
    private const int MinimumRiskWindowDays = 90;

    /// <summary>
    /// Computes the balance of an agreement.
    /// </summary>
    /// <param name="contract">The agreement.</param>
    /// <param name="asOf">The date the balance is computed at.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance.</returns>
    public Task<ContractBalanceDto> BalanceAsync(SupplierContract contract, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return BalanceCoreAsync(contract, asOf, cancellationToken);
    }

    private static decimal Round(decimal value, int scale = 2) => Math.Round(value, scale, MidpointRounding.AwayFromZero);

    private static decimal Percent(decimal part, decimal whole) => Round(part * 100m / whole);

    private static List<ContractBalanceAlertDto> AlertsOf(bool hasCeiling, decimal ordered, decimal ceiling, decimal? usedPercent, decimal threshold, decimal? shortfall, int daysLeft)
    {
        var alerts = new List<ContractBalanceAlertDto>();
        if (hasCeiling && ordered > ceiling)
        {
            alerts.Add(new ContractBalanceAlertDto("ceiling_exceeded", "critical"));
        }
        else if (usedPercent is { } used && used >= threshold)
        {
            alerts.Add(new ContractBalanceAlertDto("ceiling_near", "warning"));
        }

        if (shortfall is > 0m)
        {
            if (daysLeft < 0)
            {
                alerts.Add(new ContractBalanceAlertDto("minimum_not_met", "critical"));
            }
            else if (daysLeft <= MinimumRiskWindowDays)
            {
                alerts.Add(new ContractBalanceAlertDto("minimum_at_risk", "warning"));
            }
        }

        return alerts;
    }

    private async Task<ContractBalanceDto> BalanceCoreAsync(SupplierContract contract, DateOnly asOf, CancellationToken cancellationToken)
    {
        var orders = await figures.OrdersAsync(from: null, to: null, supplierId: null, contract.Id, cancellationToken).ConfigureAwait(false);
        var ordered = 0m;
        var received = 0m;
        var invoiced = 0m;
        var perLine = new Dictionary<Guid, decimal>();
        foreach (var line in orders.Where(o => !string.Equals(o.Status, "cancelled", StringComparison.Ordinal)).SelectMany(o => o.Lines))
        {
            var open = Math.Max(0m, line.QuantityOrdered - line.QuantityCancelled);
            ordered += open * line.UnitPrice;
            received += Math.Max(0m, line.QuantityReceived - line.QuantityReturned) * line.UnitPrice;
            invoiced += line.QuantityInvoiced * line.UnitPrice;
            if (line.SupplierContractLineId is { } contractLineId)
            {
                perLine[contractLineId] = perLine.GetValueOrDefault(contractLineId) + (open * line.UnitPrice);
            }
        }

        if (orders.Count == 0)
        {
            ordered = contract.ConsumedAmount;
        }

        var ceiling = Round(contract.TotalCommittedAmount);
        var minimum = contract.MinimumSpendAmount is { } spend ? Round(spend) : (decimal?)null;
        var threshold = Round(contract.AlertThresholdPercent);
        var hasCeiling = ceiling > 0m;
        ordered = Round(ordered);
        var remaining = hasCeiling ? Round(ceiling - ordered) : (decimal?)null;
        var used = hasCeiling ? Percent(ordered, ceiling) : (decimal?)null;
        var shortfall = minimum is { } floor ? Round(Math.Max(0m, floor - ordered)) : (decimal?)null;
        var reached = minimum is > 0m ? Percent(ordered, minimum.Value) : (decimal?)null;
        var rows = await contractLines.ListAsync(l => l.SupplierContractId == contract.Id, cancellationToken).ConfigureAwait(false);
        var lines = rows
            .OrderBy(l => l.PriceValidFrom)
            .Select(l => new ContractBalanceLineDto(
                l.Id,
                l.Description,
                l.UnitPrice,
                l.CommittedQuantity,
                l.ReleasedQuantity,
                l.CommittedQuantity is { } committed ? Math.Max(0m, committed - l.ReleasedQuantity) : null,
                Round(perLine.GetValueOrDefault(l.Id))))
            .ToList();
        return new ContractBalanceDto(
            contract.Id,
            contract.Currency,
            contract.Status,
            ceiling,
            minimum,
            ordered,
            Round(received),
            Round(invoiced),
            remaining,
            used,
            shortfall,
            reached,
            threshold,
            lines,
            AlertsOf(hasCeiling, ordered, ceiling, used, threshold, shortfall, contract.EndsAt.DayNumber - asOf.DayNumber));
    }
"""),
]

LOCKED = """if (contract.IsLocked)
{
    throw new ForbiddenAccessException(DeleteSupplierCommandHandler.LockedCode, "The contract is locked by an approval workflow.");
}
"""

SPECS = [
    dict(name="ListSupplierContracts", ns="Contracts", kind="query", result="GridResult<SupplierContractDto>", doc="Lists the supplier contracts by end date (\"GET /api/v1/procurement/contracts\").",
         params=["GridRequest Grid", "Guid? SupplierId", "string? Status"], req_usings=["FatturaFacile.Application.Grid"], hdoc="the contracts with the supplier and status filters",
         usings=["AutoMapper", "AutoMapper.QueryableExtensions", "FatturaFacile.Application.Grid", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IGridQuery", "gridQuery"), ("IMapper", "mapper")],
         body="""
var query = contracts.Query();
if (request.SupplierId is { } supplierId)
{
    query = query.Where(c => c.SupplierId == supplierId);
}

if (!string.IsNullOrWhiteSpace(request.Status))
{
    var status = request.Status.Trim();
    query = query.Where(c => c.Status == status);
}

return await gridQuery.ExecuteAsync(
    query.OrderBy(c => c.EndsAt).ThenBy(c => c.Id),
    SupplierContractListing.Columns,
    request.Grid,
    rows => rows.ProjectTo<SupplierContractDto>(mapper.ConfigurationProvider),
    cancellationToken).ConfigureAwait(false);
"""),
    dict(name="GetSupplierContract", ns="Contracts", kind="query", result="SupplierContractDto", doc="Shows a supplier contract (\"GET /api/v1/procurement/contracts/{id}\").", params=["Guid Id"],
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IMapper", "mapper")],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
return mapper.Map<SupplierContractDto>(contract);
"""),
    dict(name="CreateSupplierContract", ns="Contracts", kind="cmd-existing", result="SupplierContractDto", hdoc="creates a contract of a supplier of the tenant (draft unless a status is sent)",
         usings=["AutoMapper", "FatturaFacile.Application.Abstractions", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<Supplier>", "suppliers"), ("IRepository<SupplierContract>", "contracts"), ("ITenantProvider", "tenants"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body="""
var supplierId = request.SupplierId.Value!.Value;
if (!await suppliers.AnyAsync(s => s.Id == supplierId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Selected("supplier_id");
}

var contract = new SupplierContract
{
    SupplierId = supplierId,
    ContractNumber = request.ContractNumber.Value!.Trim(),
    Title = request.Title.Value!.Trim(),
    ContractType = request.ContractType.Value!,
    Status = request.Status.Value ?? SupplierContractStatuses.Draft,
    StartsAt = request.StartsAt.Value!.Value,
    EndsAt = request.EndsAt.Value!.Value,
    TotalCommittedAmount = Math.Round(request.TotalCommittedAmount.Value ?? 0m, 2, MidpointRounding.AwayFromZero),
    ConsumedAmount = Math.Round(request.ConsumedAmount.Value ?? 0m, 2, MidpointRounding.AwayFromZero),
    MinimumSpendAmount = request.MinimumSpendAmount.Value is { } minimum ? Math.Round(minimum, 2, MidpointRounding.AwayFromZero) : null,
    AlertThresholdPercent = request.AlertThresholdPercent.Value ?? 80m,
    Currency = (request.Currency.Value ?? "EUR").ToUpperInvariant(),
    PaymentTermsCode = request.PaymentTermsCode.Value,
    Incoterms = request.Incoterms.Value,
};
contract.AssignTenant(tenants.TenantId);
await contracts.AddAsync(contract, cancellationToken).ConfigureAwait(false);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierContractDto>(contract);
"""),
    dict(name="UpdateSupplierContract", ns="Contracts", kind="cmd-existing", result="SupplierContractDto", hdoc="changes the fields that the request sends (403 while a workflow locks the contract)",
         usings=["AutoMapper", "FatturaFacile.Application.Buying.Suppliers", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         members=["    private static decimal? Money(decimal? value) => value is { } amount ? Math.Round(amount, 2, MidpointRounding.AwayFromZero) : null;"],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
""" + LOCKED + """
contract.ContractNumber = request.ContractNumber.Value?.Trim() ?? contract.ContractNumber;
contract.Title = request.Title.Value?.Trim() ?? contract.Title;
contract.ContractType = request.ContractType.Value ?? contract.ContractType;
contract.Status = request.Status.Value ?? contract.Status;
contract.StartsAt = request.StartsAt.Value ?? contract.StartsAt;
contract.EndsAt = request.EndsAt.Value ?? contract.EndsAt;
contract.TotalCommittedAmount = request.TotalCommittedAmount.HasValue ? Math.Round(request.TotalCommittedAmount.Value ?? 0m, 2, MidpointRounding.AwayFromZero) : contract.TotalCommittedAmount;
contract.ConsumedAmount = request.ConsumedAmount.HasValue ? Math.Round(request.ConsumedAmount.Value ?? 0m, 2, MidpointRounding.AwayFromZero) : contract.ConsumedAmount;
contract.MinimumSpendAmount = request.MinimumSpendAmount.HasValue ? Money(request.MinimumSpendAmount.Value) : contract.MinimumSpendAmount;
contract.AlertThresholdPercent = request.AlertThresholdPercent.Value ?? contract.AlertThresholdPercent;
contract.Currency = request.Currency.Value?.ToUpperInvariant() ?? contract.Currency;
contract.PaymentTermsCode = request.PaymentTermsCode.HasValue ? request.PaymentTermsCode.Value : contract.PaymentTermsCode;
contract.Incoterms = request.Incoterms.HasValue ? request.Incoterms.Value : contract.Incoterms;
if (contract.EndsAt < contract.StartsAt)
{
    throw BuyingFieldErrors.Invalid("ends_at", "The ends at field must be a date after or equal to starts at.");
}

contracts.Update(contract);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierContractDto>(contract);
"""),
    dict(name="DeleteSupplierContract", ns="Contracts", kind="command", result="Unit", doc="Soft-deletes a supplier contract (\"DELETE /api/v1/procurement/contracts/{id}\"); a locked contract cannot be deleted.", params=["Guid Id"],
         req_usings=["MediatR"], hdoc="403 while a workflow locks the contract",
         usings=["FatturaFacile.Application.Buying.Suppliers", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IUnitOfWork", "unitOfWork")],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
""" + LOCKED + """
contracts.Remove(contract);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return Unit.Value;
"""),
    dict(name="ListContractLines", ns="Contracts", kind="query", result="IReadOnlyList<SupplierContractLineDto>", doc="Lists the lines of a framework agreement by price validity (\"GET /api/v1/procurement/contracts/{id}/lines\").", params=["Guid Id"],
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IRepository<SupplierContractLine>", "lines"), ("IMapper", "mapper")],
         body="""
if (!await contracts.AnyAsync(c => c.Id == request.Id, cancellationToken).ConfigureAwait(false))
{
    throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
}

var rows = await lines.ListAsync(l => l.SupplierContractId == request.Id, cancellationToken).ConfigureAwait(false);
return mapper.Map<IReadOnlyList<SupplierContractLineDto>>(rows.OrderBy(l => l.PriceValidFrom).ThenBy(l => l.Id).ToList());
"""),
    dict(name="AddContractLine", ns="Contracts", kind="cmd-existing", result="SupplierContractLineDto", hdoc="adds a priced line to a framework agreement (Laravel \"FrameworkAgreementService::addLine\")",
         usings=["AutoMapper", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IRepository<SupplierContractLine>", "lines"), ("IRepository<SupplierCatalog>", "catalogs"), ("IUnitOfWork", "unitOfWork"), ("IMapper", "mapper")],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
if (request.SupplierCatalogId.Value is { } catalogId
    && !await catalogs.AnyAsync(c => c.Id == catalogId && c.SupplierId == contract.SupplierId, cancellationToken).ConfigureAwait(false))
{
    throw BuyingFieldErrors.Invalid("supplier_catalog_id", "The catalogue entry belongs to another supplier.");
}

var validFrom = request.PriceValidFrom.Value!.Value;
var validTo = request.PriceValidTo.Value;
if (validFrom < contract.StartsAt || (validTo ?? contract.EndsAt) > contract.EndsAt)
{
    throw BuyingFieldErrors.Invalid("price_valid_from", "The price validity must stay within the agreement period.");
}

var line = new SupplierContractLine
{
    SupplierContractId = contract.Id,
    SupplierCatalogId = request.SupplierCatalogId.Value,
    Description = request.Description.Value!.Trim(),
    Uom = request.Uom.Value ?? "PCE",
    UnitPrice = Math.Round(request.UnitPrice.Value!.Value, 4, MidpointRounding.AwayFromZero),
    TaxRate = Math.Round(request.TaxRate.Value ?? 22m, 2, MidpointRounding.AwayFromZero),
    CommittedQuantity = request.CommittedQuantity.Value is { } committed ? Math.Round(committed, 4, MidpointRounding.AwayFromZero) : null,
    PriceValidFrom = validFrom,
    PriceValidTo = validTo,
};
line.AssignTenant(contract.TenantId);
await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return mapper.Map<SupplierContractLineDto>(line);
"""),
    dict(name="GetContractBalance", ns="Contracts", kind="query", result="ContractBalanceDto", doc="Shows the balance of a framework agreement (\"GET /api/v1/procurement/contracts/{id}/balance\").", params=["Guid Id"],
         usings=["FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("ContractBalanceService", "balances"), ("ITenantCalendar", "calendar")],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
return await balances.BalanceAsync(contract, today, cancellationToken).ConfigureAwait(false);
"""),
    dict(name="CallOffContract", ns="Contracts", kind="cmd-existing", result="CallOffResultDto", hdoc="creates the draft purchase order of a call-off at the agreed prices and consumes the agreement (Laravel \"ProcurementService::createPurchaseOrder\" with a contract)",
         usings=["System.Globalization", "FatturaFacile.Application.Messaging", "FatturaFacile.Application.Purchases.Orders", "FatturaFacile.Application.Sales.Documents", "FatturaFacile.Domain.Buying", "FatturaFacile.Domain.Exceptions", "FatturaFacile.Domain.Repositories"],
         deps=[("IRepository<SupplierContract>", "contracts"), ("IRepository<SupplierContractLine>", "lines"), ("ISender", "sender"), ("ITenantCalendar", "calendar"), ("IUnitOfWork", "unitOfWork")],
         members=["""    private static string LineKey(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".supplier_contract_line_id";"""],
         body="""
var contract = await contracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
    ?? throw EntityNotFoundException.For(nameof(SupplierContract), request.Id);
var orderDate = request.OrderDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
if (!string.Equals(contract.Status, SupplierContractStatuses.Active, StringComparison.Ordinal))
{
    throw BuyingFieldErrors.Invalid("supplier_contract_id", $"The agreement is {contract.Status}: no call-off can be ordered.");
}

if (contract.StartsAt > orderDate || contract.EndsAt < orderDate)
{
    throw BuyingFieldErrors.Invalid("supplier_contract_id", "The order date is outside the validity of the agreement.");
}

var requested = request.Lines.Value!;
var contractLines = await lines.ListAsync(l => l.SupplierContractId == contract.Id, cancellationToken).ConfigureAwait(false);
var items = new List<PurchaseOrderLineInput>();
var net = 0m;
for (var index = 0; index < requested.Count; index++)
{
    var lineId = requested[index].SupplierContractLineId!.Value;
    var quantity = Math.Round(requested[index].QuantityOrdered!.Value, 4, MidpointRounding.AwayFromZero);
    var contractLine = contractLines.FirstOrDefault(l => l.Id == lineId)
        ?? throw BuyingFieldErrors.Invalid(LineKey(index), "The agreement line does not belong to the agreement of the order.");
    if (contractLine.PriceValidFrom > orderDate || (contractLine.PriceValidTo is { } to && to < orderDate))
    {
        throw BuyingFieldErrors.Invalid(LineKey(index), $"The agreed price of line {(index + 1).ToString(CultureInfo.InvariantCulture)} is not valid on the order date.");
    }

    if (contractLine.CommittedQuantity is { } committed && quantity > committed - contractLine.ReleasedQuantity)
    {
        throw BuyingFieldErrors.Invalid(LineKey(index), $"Line {(index + 1).ToString(CultureInfo.InvariantCulture)} exceeds the remaining quantity of the agreement ({(committed - contractLine.ReleasedQuantity).ToString("0.####", CultureInfo.InvariantCulture)}).");
    }

    contractLine.ReleasedQuantity += quantity;
    net += Math.Round(quantity * contractLine.UnitPrice, 2, MidpointRounding.AwayFromZero);
    items.Add(new PurchaseOrderLineInput(ProductId: null, contractLine.Description, quantity, contractLine.UnitPrice, contractLine.TaxRate));
}

var consumed = contract.ConsumedAmount + net;
if (contract.TotalCommittedAmount > 0m && consumed > contract.TotalCommittedAmount)
{
    throw BuyingFieldErrors.Invalid("supplier_contract_id", "The order exceeds the remaining amount of the agreement.");
}

var order = await sender.Send(
    new SavePurchaseOrderCommand
    {
        SupplierId = new Optional<Guid?>(contract.SupplierId),
        Date = new Optional<DateOnly?>(orderDate),
        DeliveryDueDate = new Optional<DateOnly?>(request.ExpectedDeliveryDate.Value),
        Currency = new Optional<string?>(contract.Currency),
        Notes = new Optional<string?>(request.Notes.Value ?? $"Call-off of agreement {contract.ContractNumber}"),
        Items = new Optional<IReadOnlyList<PurchaseOrderLineInput>?>(items),
    },
    cancellationToken).ConfigureAwait(false);
contract.ConsumedAmount = consumed;
contracts.Update(contract);
foreach (var contractLine in contractLines)
{
    lines.Update(contractLine);
}

_ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
return new CallOffResultDto(order.Id, order.OrderNumber, order.Status, order.SupplierId, order.Currency, order.TotalNet, order.TotalGross, contract.Id);
"""),
]
