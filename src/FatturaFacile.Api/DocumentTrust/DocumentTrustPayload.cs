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

    /// <summary>Reads the body of <see cref="CreatePreservationPackageCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePreservationPackageCommand> CreatePackageAsync(JsonElement body, IValidator<CreatePreservationPackageCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePreservationPackageCommand(
            reader.ReadString(body, "document_class").Value,
            reader.ReadString(body, "name").Value,
            reader.ReadDateOnly(body, "period_from").Value,
            reader.ReadDateOnly(body, "period_to").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AddPreservationItemCommand"/>.</summary>
    /// <param name="packageId">The package.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AddPreservationItemCommand> AddItemAsync(Guid packageId, JsonElement body, IValidator<AddPreservationItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AddPreservationItemCommand(
            packageId,
            reader.ReadGuid(body, "source_id").Value,
            reader.ReadDateOnly(body, "document_date").Value,
            reader.ReadString(body, "document_number").Value,
            reader.ReadString(body, "counterpart_name").Value,
            reader.ReadString(body, "counterpart_vat_number").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PlacePreservationHoldCommand"/>.</summary>
    /// <param name="packageId">The package.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PlacePreservationHoldCommand> PlaceHoldAsync(Guid packageId, JsonElement body, IValidator<PlacePreservationHoldCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PlacePreservationHoldCommand(packageId, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
