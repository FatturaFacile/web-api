// <copyright file="VerifyDsarIdentityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Records the identity check of the requester ("POST /api/v1/privacy/dsar/{id}/verify-identity").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="Method">The verification method.</param>
public sealed record VerifyDsarIdentityCommand(Guid Id, string? Method) : ICommand<DsarRequestDto>, ITransactionalRequest;
