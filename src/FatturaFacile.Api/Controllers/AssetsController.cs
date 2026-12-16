// <copyright file="AssetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Depreciation;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The fixed assets of the asset management module: registration from a purchase document, the supplier invoice lines waiting to
/// be registered, the change of the descriptive data and the tags, the lifecycle (capitalize, commission, transfer, improve, valuate, dispose), the books and the depreciation views, module "assets" (Laravel "FixedAssetController" and
/// "AssetOperationsController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam/assets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    private const int DefaultParallelPeriods = 30;
    private const int DefaultSchedulesPerPage = 100;

    private static readonly string[] TruthyValues = ["1", "true", "on", "yes"];

    /// <summary>
    /// Registers an asset from a supplier invoice line or a purchase order item with the cost of the line: nothing is posted, and
    /// each line can become one asset only. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPost("acquire", Name = "eam.assets.acquire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Acquire([FromBody] JsonElement body, [FromServices] IValidator<AcquireAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AcquireAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_registered", "Asset registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Lists the supplier invoice lines that are not an asset yet, latest first. Query filters: only_capital and search
    /// (description), plus the grid parameters.
    /// </summary>
    /// <param name="onlyCapital">Whether only the lines flagged as capital goods are listed.</param>
    /// <param name="search">The text to find in the description.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lines, or the distinct values of a column.</returns>
    [HttpGet("pending-invoice-lines", Name = "eam.assets.pending_invoice_lines")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PendingInvoiceLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PendingInvoiceLines([FromQuery(Name = "only_capital")] string? onlyCapital, [FromQuery(Name = "search")] string? search, CancellationToken cancellationToken)
    {
        var only = onlyCapital is not null && Array.Exists(TruthyValues, value => string.Equals(value, onlyCapital.Trim(), StringComparison.OrdinalIgnoreCase));
        var result = await mediator.Send(new ListPendingInvoiceLinesQuery(GridRequestReader.Read(Request.Query), only, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.pending_invoice_lines", "Pending invoice lines", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the tag data of up to 200 assets, for batch label printing: "asset_ids[]" in the query.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags.</returns>
    [HttpGet("tags", Name = "eam.assets.tags")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetTagDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tags(CancellationToken cancellationToken)
    {
        var sent = Request.Query.Where(pair => string.Equals(pair.Key, "asset_ids", StringComparison.Ordinal) || string.Equals(pair.Key, "asset_ids[]", StringComparison.Ordinal)).SelectMany(pair => pair.Value).Where(value => value is not null).Select(value => value!).ToList();
        var query = new GetAssetTagsQuery { AssetIds = sent.Count == 0 ? default : new Optional<IReadOnlyList<string>?>(sent) };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_tags", "Asset tags", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the descriptive, warranty and insurance data of an asset: only the fields sent change.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPatch("{id:guid}", Name = "eam.assets.patch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AssetChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_saved", "Asset saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Capitalizes a registered asset: it takes the cost and the depreciation parameters, the statutory and tax books are opened and the capitalization is posted to the ledger.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPost("{id:guid}/capitalize", Name = "eam.assets.capitalize")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Capitalize(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CapitalizeAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.CapitalizeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_capitalized", "Asset capitalized", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Puts a capitalized asset in service.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPost("{id:guid}/commission", Name = "eam.assets.commission")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Commission(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CommissionAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.CommissionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_commissioned", "Asset put in service", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves an asset to another location, custodian, project or cost center. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transfer.</returns>
    [HttpPost("{id:guid}/transfer", Name = "eam.assets.transfer")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetTransferDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transfer(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransferAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.TransferAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_transferred", "Asset transferred", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Records a capitalized improvement of an asset and posts it. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The improvement.</returns>
    [HttpPost("{id:guid}/improve", Name = "eam.assets.improve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetImprovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Improve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ImproveAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ImproveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_improved", "Improvement recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revalues or impairs an asset and posts the valuation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuation.</returns>
    [HttpPost("{id:guid}/valuate", Name = "eam.assets.valuate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetValuationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Valuate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ValuateAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ValuateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_valuated", "Valuation recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reverses the impairment of an asset up to its new recoverable amount and posts the reversal. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuation of the reversal.</returns>
    [HttpPost("{id:guid}/reverse-impairment", Name = "eam.assets.reverse_impairment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetValuationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReverseImpairment(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReverseImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ReverseImpairmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.impairment_reversed", "Impairment reversed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Disposes of an asset or of a share of it (sale, scrapping, retirement, donation or loss) and posts the disposal. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disposal.</returns>
    [HttpPost("{id:guid}/dispose", Name = "eam.assets.dispose")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetDisposalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DisposeAsset(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DisposeAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.DisposeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_disposed", "Asset disposed of", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows what a disposal would do to the statutory and tax books and to the ledger, without writing anything.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("{id:guid}/dispose/preview", Name = "eam.assets.dispose.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisposalPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewDisposal(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PreviewDisposalQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AssetManagementPayload.PreviewDisposalAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.disposal_preview", "Disposal preview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the latest transfers, valuations, improvements and disposals of an asset (at most 100 of each).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The history.</returns>
    [HttpGet("{id:guid}/history", Name = "eam.assets.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssetHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAssetHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_history", "Asset history", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the parallel depreciation books of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The books.</returns>
    [HttpGet("{id:guid}/books", Name = "eam.assets.books")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetBookDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Books(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAssetBooksQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_books", "Asset books", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Configures a parallel book of an asset (Swiss AFC declining, linear or immediate, Italian D.M. 1988): only the fields sent change.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="ledgerType">The ledger type: statutory, tax, ifrs, management, or the alias civil or fiscal.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book.</returns>
    [HttpPut("{id:guid}/books/{ledgerType}", Name = "eam.assets.books.configure")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetBookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfigureBook(Guid id, string ledgerType, [FromBody] JsonElement body, [FromServices] IValidator<ConfigureAssetBookCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ConfigureBookAsync(id, ledgerType, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_book_saved", "Asset book saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares the statutory and the tax depreciation of an asset over the years: query "period_type" (default yearly) and "periods" (1 to 120, default 30).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="periodType">The period type.</param>
    /// <param name="periods">The most periods compared.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparison.</returns>
    [HttpGet("{id:guid}/parallel-schedules", Name = "eam.assets.parallel_schedules")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ParallelScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ParallelSchedules(Guid id, [FromQuery(Name = "period_type")] string? periodType, [FromQuery(Name = "periods")] string? periods, CancellationToken cancellationToken)
    {
        var count = int.TryParse(periods, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var parsed) ? parsed : DefaultParallelPeriods;
        var result = await mediator.Send(new GetParallelSchedulesQuery(id, string.IsNullOrWhiteSpace(periodType) ? "yearly" : periodType, count), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.parallel_schedules", "Parallel depreciation schedules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the depreciation schedules of an asset, ordered by ledger type and period: query "ledger_type" and the grid parameters (100 rows by default).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="ledgerType">The ledger type (or alias) to list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of schedules, or the distinct values of a column.</returns>
    [HttpGet("{id:guid}/depreciation-schedules", Name = "eam.assets.depreciation_schedules")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DepreciationScheduleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DepreciationSchedules(Guid id, [FromQuery(Name = "ledger_type")] string? ledgerType, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDepreciationSchedulesQuery(id, ledgerType, GridRequestReader.Read(Request.Query, DefaultSchedulesPerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.depreciation_schedules", "Depreciation schedules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Projects the depreciation of an asset book from the next period on, without writing anything: query "ledger_type" (default statutory),
    /// "period_type" (default yearly), "periods" (1 to 600, default 60) and "units_per_period".
    /// </summary>
    /// <param name="id">The asset.</param>
    /// <param name="ledgerType">The ledger type.</param>
    /// <param name="periodType">The period type.</param>
    /// <param name="periods">The most periods projected.</param>
    /// <param name="unitsPerPeriod">The units produced in each period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The projected periods.</returns>
    [HttpGet("{id:guid}/depreciation-preview", Name = "eam.assets.depreciation_preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DepreciationPreviewRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DepreciationPreview(
        Guid id,
        [FromQuery(Name = "ledger_type")] string? ledgerType,
        [FromQuery(Name = "period_type")] string? periodType,
        [FromQuery(Name = "periods")] string? periods,
        [FromQuery(Name = "units_per_period")] string? unitsPerPeriod,
        CancellationToken cancellationToken)
    {
        var query = new PreviewDepreciationQuery
        {
            AssetId = id,
            LedgerType = Sent(ledgerType),
            PeriodType = Sent(periodType),
            Periods = Sent(periods),
            UnitsPerPeriod = Sent(unitsPerPeriod),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.depreciation_preview", "Depreciation preview", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the tag data of an asset: the barcode value, the QR payload and the label lines.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tag.</returns>
    [HttpGet("{id:guid}/tag", Name = "eam.assets.tag")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssetTagDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tag(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAssetTagQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_tag", "Asset tag", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static Optional<string?> Sent(string? value) => string.IsNullOrWhiteSpace(value) ? default : new Optional<string?>(value);
}
