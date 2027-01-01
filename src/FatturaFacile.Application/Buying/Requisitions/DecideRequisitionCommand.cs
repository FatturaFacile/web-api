// <copyright file="DecideRequisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Approves or rejects the tier of a requisition that waits for a decision.
/// </summary>
/// <param name="Id">The requisition.</param>
/// <param name="Approve"><see langword="true"/> to approve, <see langword="false"/> to reject.</param>
/// <param name="Comment">The comment (required, at least 3 characters, to reject on the v1 routes).</param>
/// <param name="Channel">The channel ("web" or "mobile"), "web" when omitted.</param>
/// <param name="IpAddress">The client address.</param>
/// <param name="UserAgent">The client user agent.</param>
/// <param name="Legacy">Whether the legacy rules apply (the reason is optional).</param>
public sealed record DecideRequisitionCommand(Guid Id, bool Approve, string? Comment = null, string? Channel = null, string? IpAddress = null, string? UserAgent = null, bool Legacy = false)
    : ICommand<RequisitionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the channel of a decision taken through a signed link; it replaces <see cref="Channel"/> and no request body sets it.
    /// </summary>
    public string? OneClickChannel { get; init; }
}
