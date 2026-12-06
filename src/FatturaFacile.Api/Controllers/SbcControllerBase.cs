// <copyright file="SbcControllerBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The shared plumbing of the sales bounded context controllers: the module name and the responses of a list, a creation and an
/// update.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
public abstract class SbcControllerBase(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module of the sales bounded context routes.
    /// </summary>
    public const string Module = "sales_bounded_context";

    /// <summary>
    /// Gets the mediator.
    /// </summary>
    protected ISender Mediator => mediator;

    /// <summary>
    /// Gets the localized messages.
    /// </summary>
    protected ResourceMessages Messages => messages;

    /// <summary>
    /// Lists the records of a resource with the grid protocol: a page, or the distinct values of a column.
    /// </summary>
    /// <typeparam name="TDto">The record response type.</typeparam>
    /// <param name="label">The label key of the resource under "api.labels".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    protected async Task<IActionResult> ListAsync<TDto>(string label, CancellationToken cancellationToken)
    {
        var result = await Mediator.Send(new ListSbcRecordsQuery<TDto>(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        object body = result.IsValues
            ? ApiResponse.Values(result.Values!)
            : ApiResponse.Paged(result.Page!, await Messages.ForResourceAsync("list_retrieved", label, cancellationToken).ConfigureAwait(false));
        return Ok(body);
    }

    /// <summary>
    /// Answers 201 with a created record.
    /// </summary>
    /// <typeparam name="TDto">The record response type.</typeparam>
    /// <param name="record">The created record.</param>
    /// <param name="label">The label key of the resource under "api.labels".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected async Task<IActionResult> CreatedAsync<TDto>(TDto record, string label, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(record, await Messages.ForResourceAsync("created", label, cancellationToken).ConfigureAwait(false)));

    /// <summary>
    /// Answers 200 with an updated record.
    /// </summary>
    /// <typeparam name="TDto">The record response type.</typeparam>
    /// <param name="record">The updated record.</param>
    /// <param name="label">The label key of the resource under "api.labels".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    protected async Task<IActionResult> UpdatedAsync<TDto>(TDto record, string label, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(record, await Messages.ForResourceAsync("updated", label, cancellationToken).ConfigureAwait(false)));
}
