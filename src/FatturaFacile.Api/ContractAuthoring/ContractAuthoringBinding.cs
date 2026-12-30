// <copyright file="ContractAuthoringBinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Clauses;
using FatturaFacile.Application.ContractAuthoring.Comments;
using FatturaFacile.Application.ContractAuthoring.Rounds;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.ContractAuthoring.Templates;
using FatturaFacile.Application.ContractAuthoring.Versions;

namespace FatturaFacile.Api.ContractAuthoring;

/// <summary>
/// Puts the identifiers of the route on the contract authoring commands that are bound from a body.
/// </summary>
internal static class ContractAuthoringBinding
{
    /// <summary>
    /// Gets the body-bound commands whose kind comes from the route. The model binder must not validate their members, or
    /// it would require the kind of the body before the route value is put on the command; the request validators check
    /// the body.
    /// </summary>
    public static IReadOnlyList<Type> CommandsCompletedByTheRoute { get; } =
    [
        typeof(OpenContractRoundCommand),
        typeof(CreateContractVersionCommand),
        typeof(CreateContractVersionFromTemplateCommand),
        typeof(CreateContractSignatureRequestCommand),
    ];

    /// <summary>Puts the clause of the route on a version command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static AddContractClauseVersionCommand With(AddContractClauseVersionCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the clause of the route on a state command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static TransitionContractClauseCommand With(TransitionContractClauseCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the clause of the route on a fallback command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The clause of the route.</param>
    /// <returns>The command.</returns>
    public static AddContractClauseFallbackCommand With(AddContractClauseFallbackCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the kind and the contract of the route on a negotiation round command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="kind">The kind of contract of the route.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static OpenContractRoundCommand With(OpenContractRoundCommand body, string kind, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Kind = kind, ContractId = id };
    }

    /// <summary>Puts the kind and the contract of the route on a version command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="kind">The kind of contract of the route.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static CreateContractVersionCommand With(CreateContractVersionCommand body, string kind, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Kind = kind, ContractId = id };
    }

    /// <summary>Puts the kind and the contract of the route on a template assembly command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="kind">The kind of contract of the route.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static CreateContractVersionFromTemplateCommand With(CreateContractVersionFromTemplateCommand body, string kind, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Kind = kind, ContractId = id };
    }

    /// <summary>Puts the version of the route on a comment command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The version of the route.</param>
    /// <returns>The command.</returns>
    public static CreateContractCommentCommand With(CreateContractCommentCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { VersionId = id };
    }

    /// <summary>Puts the round of the route on a close command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The round of the route.</param>
    /// <returns>The command.</returns>
    public static CloseContractRoundCommand With(CloseContractRoundCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the request of the route and the address of the caller on a signing command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The request of the route.</param>
    /// <param name="clientIp">The address the call came from, or null.</param>
    /// <returns>The command.</returns>
    public static SignContractSignatureRequestCommand With(SignContractSignatureRequestCommand body, Guid id, string? clientIp)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id, ClientIp = clientIp };
    }

    /// <summary>Puts the request of the route on a refusal command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The request of the route.</param>
    /// <returns>The command.</returns>
    public static DeclineContractSignatureRequestCommand With(DeclineContractSignatureRequestCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the template of the route on a preview query.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The template of the route.</param>
    /// <returns>The query.</returns>
    public static PreviewContractTemplateQuery With(PreviewContractTemplateQuery body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the kind and the contract of the route on a signature request command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="kind">The kind of contract of the route.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static CreateContractSignatureRequestCommand With(CreateContractSignatureRequestCommand body, string kind, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Kind = kind, ContractId = id };
    }
}
