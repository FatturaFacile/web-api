// <copyright file="AssistantService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Assistant.Catalogue;
using FatturaFacile.Application.Assistant.Dtos;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Assistant;
using FatturaFacile.Domain.Enums;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Assistant.Services;

/// <summary>
/// Answers a natural-language question from the fixed catalogue: a resolver picks a query key,
/// the catalogue validates its integer parameters, the caller's role is checked, and the query runs
/// read-only for the active tenant. Every question is logged, even when unmatched or refused.
/// </summary>
/// <param name="catalogue">The query catalogue.</param>
/// <param name="keywords">The local keyword intent resolver.</param>
/// <param name="model">The model intent resolver.</param>
/// <param name="runner">The read-only query runner.</param>
/// <param name="gate">The module access gate.</param>
/// <param name="store">The thread and question log store.</param>
/// <param name="options">The assistant options.</param>
public sealed class AssistantService(
    QueryCatalogue catalogue,
    KeywordIntentResolver keywords,
    ModelIntentResolver model,
    IAssistantReadOnlyRunner runner,
    IModuleAccessGate gate,
    AssistantStore store,
    IOptions<AssistantOptions> options)
{
    /// <summary>
    /// Answers a question from the catalogue and logs it to a new or existing thread.
    /// </summary>
    /// <param name="userId">The caller user identifier.</param>
    /// <param name="tenantId">The active tenant identifier.</param>
    /// <param name="question">The natural-language question.</param>
    /// <param name="threadId">The optional existing thread identifier owned by the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer DTO.</returns>
    public Task<AssistantAnswerDto> AskAsync(
        Guid userId,
        Guid tenantId,
        string question,
        Guid? threadId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(question);
        return AskCoreAsync(userId, tenantId, question, threadId, cancellationToken);
    }

    /// <summary>
    /// Returns the catalogue entries the caller is permitted to read.
    /// </summary>
    /// <param name="userId">The caller user identifier.</param>
    /// <param name="tenantId">The active tenant identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The permitted catalogue entries.</returns>
    public async Task<IReadOnlyList<AssistantCatalogueEntryDto>> AvailableToAsync(
        Guid userId,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        var result = new List<AssistantCatalogueEntryDto>();
        foreach (var query in catalogue.All())
        {
            if (await CanReadAsync(userId, tenantId, query, cancellationToken).ConfigureAwait(false))
            {
                result.Add(new AssistantCatalogueEntryDto
                {
                    Key = query.Key,
                    Description = query.Description,
                    Parameters = query.Parameters,
                });
            }
        }

        return result;
    }

    private async Task<AssistantAnswerDto> AskCoreAsync(
        Guid userId,
        Guid tenantId,
        string question,
        Guid? threadId,
        CancellationToken cancellationToken)
    {
        var existingThread = await store.RequireOwnThreadAsync(userId, threadId, cancellationToken).ConfigureAwait(false);
        var (resolverName, intent) = await ResolveAsync(tenantId, question, cancellationToken).ConfigureAwait(false);
        var query = intent is null ? null : catalogue.Find(intent.QueryKey);

        if (query is null)
        {
            return await store.RecordAsync(
                new AssistantRecordInput(
                    userId,
                    tenantId,
                    existingThread,
                    question,
                    resolverName,
                    AssistantOutcomes.Unmatched,
                    Query: null,
                    Parameters: new Dictionary<string, int>(StringComparer.Ordinal),
                    Rows: []),
                cancellationToken).ConfigureAwait(false);
        }

        var parameters = QueryCatalogue.ValidateParameters(query, intent!.Parameters);

        if (!await CanReadAsync(userId, tenantId, query, cancellationToken).ConfigureAwait(false))
        {
            return await store.RecordAsync(
                new AssistantRecordInput(
                    userId,
                    tenantId,
                    existingThread,
                    question,
                    resolverName,
                    AssistantOutcomes.Forbidden,
                    query,
                    parameters,
                    Rows: []),
                cancellationToken).ConfigureAwait(false);
        }

        try
        {
            var rows = await runner.RunAsync(
                ct => query.RunAsync(tenantId, parameters, ct),
                cancellationToken).ConfigureAwait(false);

            return await store.RecordAsync(
                new AssistantRecordInput(
                    userId,
                    tenantId,
                    existingThread,
                    question,
                    resolverName,
                    AssistantOutcomes.Answered,
                    query,
                    parameters,
                    rows),
                cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return await store.RecordAsync(
                new AssistantRecordInput(
                    userId,
                    tenantId,
                    existingThread,
                    question,
                    resolverName,
                    AssistantOutcomes.Failed,
                    query,
                    parameters,
                    Rows: []),
                cancellationToken).ConfigureAwait(false);
        }
    }

    private Task<bool> CanReadAsync(Guid userId, Guid tenantId, ICatalogueQuery query, CancellationToken cancellationToken) =>
        gate.AllowsAsync(userId, tenantId, query.Module, ModuleAccessLevel.Read, cancellationToken);

    private async Task<(string ResolverName, ResolvedIntent? Intent)> ResolveAsync(
        Guid tenantId,
        string question,
        CancellationToken cancellationToken)
    {
        var allQueries = catalogue.All();
        var resolver = ResolverFor();

        try
        {
            var intent = await resolver.ResolveAsync(tenantId, question, allQueries, cancellationToken).ConfigureAwait(false);
            return (resolver.Name, intent);
        }
        catch (InvalidOperationException) when (!ReferenceEquals(resolver, keywords))
        {
            var fallback = await keywords.ResolveAsync(tenantId, question, allQueries, cancellationToken).ConfigureAwait(false);
            return (keywords.Name, fallback);
        }
    }

    private IIntentResolver ResolverFor() =>
        string.Equals(options.Value.Driver, AssistantOptions.LocalDriver, StringComparison.OrdinalIgnoreCase)
            ? keywords
            : model;
}
