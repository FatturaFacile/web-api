import os

nl = chr(10)
payloads = r"C:/Users/david/source/repos/forks/forkB/FatturaFacile.Api/Receivables"
controllers = r"C:/Users/david/source/repos/forks/forkB/FatturaFacile.Api/Controllers"
os.makedirs(payloads, exist_ok=True)


def gen(folder, name, body):
    header = '// <copyright file="{0}.cs" company="Fattura Facile">\n// Copyright (c) Fattura Facile. All rights reserved.\n// </copyright>\n\n'.format(name)
    with open(os.path.join(folder, name + ".cs"), "w", encoding="utf-8", newline="\n") as handle:
        handle.write(header + body.strip("\n") + "\n")


gen(payloads, "ItemsFilterPayload", """
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// Reads the query string of the receivables endpoints into a <see cref="ReceivablesFilter"/>.
/// </summary>
public static class ItemsFilterPayload
{
    /// <summary>
    /// Reads the filters; absent parameters are left empty and invalid ones are reported by the validator.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The raw filters.</returns>
    public static ReceivablesFilter Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ReceivablesFilter(QueryGuids.Read(Value(query, "customer_id")), Value(query, "document_type"), Value(query, "currency"), Value(query, "status"))
        {
            Bucket = Value(query, "bucket"),
            OpenOnly = Value(query, "open_only"),
            DueFrom = Value(query, "due_from"),
            DueTo = Value(query, "due_to"),
            IssuedFrom = Value(query, "issued_from"),
            IssuedTo = Value(query, "issued_to"),
            ValueFrom = Value(query, "value_from"),
            ValueTo = Value(query, "value_to"),
            From = Value(query, "from"),
            To = Value(query, "to"),
        };
    }

    private static string? Value(IQueryCollection query, string key) => query.TryGetValue(key, out var values) ? values.ToString() : null;
}
""")

gen(payloads, "ItemsDisputePayload", """
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the dispute endpoint: disputed (boolean) and reason.
/// </summary>
public sealed class ItemsDisputePayload
{
    private readonly JsonFieldReader _reader;
    private readonly DisputeReceivableItemCommand _template;

    private ItemsDisputePayload(JsonFieldReader reader, DisputeReceivableItemCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ItemsDisputePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new DisputeReceivableItemCommand(Guid.Empty)
        {
            Disputed = reader.ReadBoolean(body, "disputed"),
            Reason = reader.ReadString(body, "reason"),
        };
        return new ItemsDisputePayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="itemId">The item of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<DisputeReceivableItemCommand> EnsureTypesAsync(Guid itemId, IValidator<DisputeReceivableItemCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { ItemId = itemId }, validator, cancellationToken);
}
""")

gen(payloads, "ItemsAllocatePayload", """
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the allocate endpoint: a list of allocations.
/// </summary>
public sealed class ItemsAllocatePayload
{
    private readonly JsonFieldReader _reader;
    private readonly AllocateReceivablesCommand _template;

    private ItemsAllocatePayload(JsonFieldReader reader, AllocateReceivablesCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ItemsAllocatePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new AllocateReceivablesCommand
        {
            Allocations = reader.ReadArray(body, "allocations").Select((line, index) => ReadLine(reader, line, index)),
        };
        return new ItemsAllocatePayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AllocateReceivablesCommand> EnsureTypesAsync(IValidator<AllocateReceivablesCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template, validator, cancellationToken);

    private static AllocationLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "allocations." + index.ToString(CultureInfo.InvariantCulture);
        return new AllocationLineInput(
            reader.ReadGuid(line, "receivable_item_id", key + ".receivable_item_id").Value,
            reader.ReadString(line, "type", key + ".type").Value,
            reader.ReadDecimal(line, "amount", key + ".amount").Value,
            reader.ReadDateOnly(line, "value_date", key + ".value_date").Value,
            reader.ReadGuid(line, "source_id", key + ".source_id").Value,
            reader.ReadString(line, "reference", key + ".reference").Value,
            reader.ReadString(line, "notes", key + ".notes").Value);
    }
}
""")

gen(payloads, "StatementSendPayload", """
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Items;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The body of the statement send endpoint: from, to, recipient and locale.
/// </summary>
public sealed class StatementSendPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SendCustomerStatementCommand _template;

    private StatementSendPayload(JsonFieldReader reader, SendCustomerStatementCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static StatementSendPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SendCustomerStatementCommand(Guid.Empty)
        {
            From = reader.ReadDateOnly(body, "from"),
            To = reader.ReadDateOnly(body, "to"),
            Recipient = reader.ReadString(body, "recipient"),
            Locale = reader.ReadString(body, "locale"),
        };
        return new StatementSendPayload(reader, template);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="customerId">The customer of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SendCustomerStatementCommand> EnsureTypesAsync(Guid customerId, IValidator<SendCustomerStatementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { CustomerId = customerId }, validator, cancellationToken);
}
""")

# ------------------------------------------------------------------ controllers
gen(controllers, "ReceivablesItemsController", """
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The receivable items, their allocations and disputes (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the receivable items.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items.</returns>
    [HttpGet("items", Name = "invoicing.receivables.items.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReceivableItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListReceivableItemsQuery(GridRequestReader.Read(Request.Query), ItemsFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Shows one receivable item with its allocations.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with its allocations.</returns>
    [HttpGet("items/{id:guid}", Name = "invoicing.receivables.items.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new GetReceivableItemQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Opens or closes the dispute of an item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPost("items/{id:guid}/dispute", Name = "invoicing.receivables.items.dispute")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReceivableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispute(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DisputeReceivableItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ItemsDisputePayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.disputed", "Dispute updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Records allocations against receivable items in one transaction.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations and the touched items.</returns>
    [HttpPost("allocations", Name = "invoicing.receivables.allocations.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Allocate([FromBody] JsonElement body, [FromServices] IValidator<AllocateReceivablesCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ItemsAllocatePayload.Parse(body);
        var result = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.allocated", "Allocations recorded", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.receivables.items.index", new { version = "1" }, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reverses an allocation.
    /// </summary>
    /// <param name="id">The allocation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversed allocation.</returns>
    [HttpPost("allocations/{id:guid}/reverse", Name = "invoicing.receivables.allocations.reverse")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReceivableAllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, CancellationToken cancellationToken)
    {
        var allocation = await mediator.Send(new ReverseReceivableAllocationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.reversed", "Allocation reversed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(allocation, message));
    }
}
""")

gen(controllers, "ReceivablesCustomerController", """
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The receivables of one customer: ledger, unreconciled payments and statement (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables/customers/{customerId:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesCustomerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The media type of a PDF.
    /// </summary>
    public const string PdfContentType = "application/pdf";

    /// <summary>
    /// The media type of a spreadsheet.
    /// </summary>
    public const string SpreadsheetContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// Shows the receivables ledger of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger.</returns>
    [HttpGet("ledger", Name = "invoicing.receivables.customers.ledger")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<ReceivableLedgerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ledger(Guid customerId, CancellationToken cancellationToken)
    {
        var ledger = await mediator.Send(new GetReceivableLedgerQuery(customerId, ItemsFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(ledger, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the payments of a customer that are not fully allocated.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payments.</returns>
    [HttpGet("unreconciled-payments", Name = "invoicing.receivables.customers.unreconciled-payments")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UnreconciledPaymentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UnreconciledPayments(Guid customerId, CancellationToken cancellationToken)
    {
        var payments = await mediator.Send(new ListUnreconciledPaymentsQuery(customerId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payments, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Builds the statement of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpGet("statement", Name = "invoicing.receivables.customers.statement")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statement(Guid customerId, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new GetCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Retrieved(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Downloads the statement of a customer as a PDF.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("statement/pdf", Name = "invoicing.receivables.customers.statement.pdf")]
    [ModuleAccess(SalesOrdersController.Module)]
    [Produces(PdfContentType)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> StatementPdf(Guid customerId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query), Spreadsheet: false), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Downloads the statement of a customer as a spreadsheet.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The spreadsheet.</returns>
    [HttpGet("statement/xlsx", Name = "invoicing.receivables.customers.statement.xlsx")]
    [ModuleAccess(SalesOrdersController.Module)]
    [Produces(SpreadsheetContentType)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> StatementXlsx(Guid customerId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportCustomerStatementQuery(customerId, ItemsFilterPayload.Read(Request.Query), Spreadsheet: true), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Queues the delivery of the statement by mail.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The queued dispatch.</returns>
    [HttpPost("statement/send", Name = "invoicing.receivables.customers.statement.send")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDispatchDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendStatement(Guid customerId, [FromBody] JsonElement body, [FromServices] IValidator<SendCustomerStatementCommand> validator, CancellationToken cancellationToken)
    {
        var payload = StatementSendPayload.Parse(body);
        var dispatch = await mediator.Send(await payload.EnsureTypesAsync(customerId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.queued", "Statement queued for delivery", cancellationToken).ConfigureAwait(false);
        return Accepted(ApiResponse.Success(dispatch, message));
    }

    private Task<string> Retrieved(CancellationToken cancellationToken) =>
        messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken);
}
""")

gen(controllers, "CustomerLedgerController", """
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Items;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The customer ledger: the entries and their aging (module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/customer-ledger/{customerId:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomerLedgerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The default page size of the ledger.
    /// </summary>
    public const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the ledger entries of a customer.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of entries.</returns>
    [HttpGet("statement", Name = "invoicing.customer-ledger.statement")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomerLedgerEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Statement(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCustomerLedgerEntriesQuery(customerId, GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Shows the aging of the invoices of a customer ledger.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging buckets.</returns>
    [HttpGet("aging", Name = "invoicing.customer-ledger.aging")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerLedgerAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Aging(Guid customerId, CancellationToken cancellationToken)
    {
        var aging = await mediator.Send(new GetCustomerLedgerAgingQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(aging, message));
    }
}
""")
print("api done")
