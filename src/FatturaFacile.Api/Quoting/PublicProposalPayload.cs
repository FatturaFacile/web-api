// <copyright file="PublicProposalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FluentValidation;

namespace FatturaFacile.Api.Quoting;

/// <summary>
/// Reads the JSON bodies of the public proposal routes into commands; a field of the wrong type is reported with the rule
/// violations of the other fields.
/// </summary>
public static class PublicProposalPayload
{
    /// <summary>Reads the PIN of a proposal.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<VerifyPublicQuoteAccessCommand> VerifyPinAsync(string token, JsonElement body, string? ipAddress, IValidator<VerifyPublicQuoteAccessCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyPublicQuoteAccessCommand(token, reader.ReadString(body, "pin").Value, ipAddress);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the choices of the customer on the optional lines.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateCustomerQuoteSelectionsCommand> SelectionsAsync(string token, string? session, JsonElement body, string? ipAddress, IValidator<UpdateCustomerQuoteSelectionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCustomerQuoteSelectionsCommand(token, session, reader.ReadBooleanMap(body, "selections").Value, ipAddress);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the signer of a proposal.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="userAgent">The browser of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<InitiateQuoteSignatureCommand> InitiateSignatureAsync(string token, string? session, JsonElement body, string? ipAddress, string? userAgent, IValidator<InitiateQuoteSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new InitiateQuoteSignatureCommand(
            token,
            session,
            reader.ReadString(body, "signer_name").Value,
            reader.ReadString(body, "signer_role").Value,
            reader.ReadString(body, "signer_email").Value,
            reader.ReadString(body, "signer_phone").Value,
            reader.ReadString(body, "otp_channel").Value,
            reader.ReadBoolean(body, "consent").Value,
            ipAddress,
            userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the one-time code of a signature.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="userAgent">The browser of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CompleteQuoteSignatureCommand> CompleteSignatureAsync(string token, string? session, JsonElement body, string? ipAddress, string? userAgent, IValidator<CompleteQuoteSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompleteQuoteSignatureCommand(token, session, reader.ReadString(body, "envelope_id").Value, reader.ReadString(body, "otp").Value, ipAddress, userAgent);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reason of a rejection.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectPublicQuoteCommand> RejectAsync(string token, string? session, JsonElement body, string? ipAddress, IValidator<RejectPublicQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectPublicQuoteCommand(token, session, reader.ReadString(body, "reason").Value, ipAddress);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a comment of the customer.</summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="session">The session opened with the PIN.</param>
    /// <param name="body">The body.</param>
    /// <param name="ipAddress">The address of the customer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PostPublicQuoteCommentCommand> CommentAsync(string token, string? session, JsonElement body, string? ipAddress, IValidator<PostPublicQuoteCommentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostPublicQuoteCommentCommand(
            token,
            session,
            reader.ReadString(body, "body").Value,
            reader.ReadGuid(body, "line_id").Value,
            reader.ReadString(body, "author_name").Value,
            ipAddress);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
