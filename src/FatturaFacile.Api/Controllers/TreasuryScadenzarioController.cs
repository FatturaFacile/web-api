// <copyright file="TreasuryScadenzarioController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Scadenzario;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The unified scadenzario, module "treasury" (Laravel "ScadenzarioController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryScadenzarioController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>
    /// Lists what falls due in a period: customer receivables, supplier payables and F24 deadlines, by date, with totals per currency. The
    /// default period is the last 30 and the next 60 days; at most 400 days.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="sources">The sources: "receivables", "payables" and "f24", every one when left out.</param>
    /// <param name="bracketedSources">The same, sent as "sources[]".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries, with the period, the totals and the truncation flag in the metadata.</returns>
    [HttpGet("scadenzario", Name = "treasury.scadenzario")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScadenzarioEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery(Name = "sources")] string[]? sources,
        [FromQuery(Name = "sources[]")] string[]? bracketedSources,
        CancellationToken cancellationToken)
    {
        List<string> requested = [.. (sources ?? []).Concat(bracketedSources ?? []).Where(s => !string.IsNullOrEmpty(s))];
        var result = await mediator.Send(new GetScadenzarioQuery(from, to, requested), cancellationToken).ConfigureAwait(false);
        var entries = new List<ScadenzarioEntryDto>(result.Entries.Count);
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entry in result.Entries)
        {
            if (entry.DeadlineKind is not { } kind)
            {
                entries.Add(entry);
                continue;
            }

            if (!labels.TryGetValue(kind, out var label))
            {
                labels[kind] = label = await messages.TranslateAsync("treasury.f24_deadlines." + kind, kind + " :period", cancellationToken).ConfigureAwait(false);
            }

            entries.Add(entry with { Label = label.Replace(":period", entry.DeadlinePeriod, StringComparison.Ordinal) });
        }

        var message = await messages.TranslateAsync("treasury.messages.scadenzario_listed", "Scadenzario retrieved", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["from"] = result.From,
            ["to"] = result.To,
            ["summary"] = result.Summary,
            ["truncated"] = result.Truncated,
        };
        return Ok(ApiResponse.Success<IReadOnlyList<ScadenzarioEntryDto>>(entries, message, meta));
    }
}
