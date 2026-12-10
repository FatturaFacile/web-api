// <copyright file="ClmCommandBinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Contracts;
using FatturaFacile.Application.Clm.Links;

namespace FatturaFacile.Api.Clm;

/// <summary>
/// Puts the contract of the route on the commands that are bound from a body.
/// </summary>
internal static class ClmCommandBinding
{
    /// <summary>Puts the contract of the route on a version command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static CreateClmVersionCommand With(CreateClmVersionCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the contract of the route on a send-for-signature command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static SendClmContractForSignatureCommand With(SendClmContractForSignatureCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the contract of the route on a double-signature command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static SignClmContractDoubleArt1341Command With(SignClmContractDoubleArt1341Command body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the contract of the route on a termination notice command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static RecordClmTerminationNoticeCommand With(RecordClmTerminationNoticeCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }

    /// <summary>Puts the contract of the route on a link command.</summary>
    /// <param name="body">The bound body.</param>
    /// <param name="id">The contract of the route.</param>
    /// <returns>The command.</returns>
    public static AttachClmLinkedRecordCommand With(AttachClmLinkedRecordCommand body, Guid id)
    {
        ArgumentNullException.ThrowIfNull(body);
        return body with { Id = id };
    }
}
