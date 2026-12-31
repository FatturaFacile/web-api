// <copyright file="ToolDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Tools;

namespace FatturaFacile.Application.Tools;

/// <summary>
/// The rules shared by the draft handlers. A draft is private: every read is restricted to the current user on top of the
/// tenant filter, so another member of the same company gets "not found".
/// </summary>
/// <param name="documents">The drafts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ToolDocuments(IRepository<ToolDocument> documents, ICurrentUserService currentUser, IMapper mapper)
{
    /// <summary>Rejects a tool that does not exist or keeps no drafts.</summary>
    /// <param name="tool">The tool.</param>
    /// <exception cref="EntityNotFoundException">The tool is unknown.</exception>
    public static void RequireTool(string tool)
    {
        if (!ToolIds.WithDocuments.Contains(tool))
        {
            throw ToolDocumentErrors.UnknownTool();
        }
    }

    /// <summary>Copies the validated input onto a draft.</summary>
    /// <param name="document">The draft.</param>
    /// <param name="input">The input.</param>
    public static void Apply(ToolDocument document, ToolDocumentInput input)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(input);
        document.Title = input.Title!.Trim();
        document.SchemaVersion = input.SchemaVersion!.Value;
        document.Payload = input.Payload!.Value.GetRawText();
    }

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireOwner() =>
        currentUser.UserId ?? throw new ForbiddenAccessException("user_context_required", "A signed-in user is required.");

    /// <summary>Gets the drafts of the current user for a tool.</summary>
    /// <param name="tool">The tool.</param>
    /// <returns>The query.</returns>
    public IQueryable<ToolDocument> Own(string tool)
    {
        RequireTool(tool);
        var owner = RequireOwner();
        return documents.Query().Where(d => d.OwnerUserId == owner && d.Tool == tool && d.DeletedAt == null);
    }

    /// <summary>Gets a draft of the current user.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    /// <exception cref="EntityNotFoundException">The draft does not exist for this user and tool.</exception>
    public async Task<ToolDocument> RequireAsync(string tool, Guid id, CancellationToken cancellationToken)
    {
        RequireTool(tool);
        var owner = RequireOwner();
        var document = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return document is { IsDeleted: false } && document.OwnerUserId == owner && string.Equals(document.Tool, tool, StringComparison.Ordinal)
            ? document
            : throw ToolDocumentErrors.NotFound();
    }

    /// <summary>Gets the draft with its content, for the response.</summary>
    /// <param name="document">The draft.</param>
    /// <returns>The representation.</returns>
    public ToolDocumentDto Present(ToolDocument document) => mapper.Map<ToolDocumentDto>(document);

    /// <summary>Gets the draft without its content, for the list.</summary>
    /// <param name="document">The draft.</param>
    /// <returns>The representation.</returns>
    public ToolDocumentSummaryDto Summarize(ToolDocument document) => mapper.Map<ToolDocumentSummaryDto>(document);
}
