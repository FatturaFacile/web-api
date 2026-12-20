// <copyright file="DocumentTrustPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DocumentTrust;
using FluentValidation;

namespace FatturaFacile.Api.DocumentTrust;

/// <summary>Reads the bodies of the requests of the preservation archive.</summary>
public static class DocumentTrustPayload
{
    /// <summary>Reads the body of <see cref="PreserveDocumentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PreserveDocumentCommand> PreserveAsync(JsonElement body, IValidator<PreserveDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PreserveDocumentCommand(reader.ReadString(body, "document_type").Value, reader.ReadGuid(body, "document_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ProposeDisposalCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ProposeDisposalCommand> ProposeAsync(JsonElement body, IValidator<ProposeDisposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ProposeDisposalCommand(reader.ReadGuid(body, "package_id").Value, reader.ReadString(body, "note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ApproveDisposalCommand"/>.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveDisposalCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveDisposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveDisposalCommand(id, reader.ReadString(body, "note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RejectDisposalCommand"/>.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectDisposalCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectDisposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectDisposalCommand(id, reader.ReadString(body, "note").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
