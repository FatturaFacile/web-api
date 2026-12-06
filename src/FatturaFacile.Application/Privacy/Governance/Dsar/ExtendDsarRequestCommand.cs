// <copyright file="ExtendDsarRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Dsar;

/// <summary>
/// Extends the deadline of a request once ("POST /api/v1/privacy/dsar/{id}/extend").
/// </summary>
/// <param name="Id">The request identifier.</param>
/// <param name="Days">The days to add, 1 to 60.</param>
/// <param name="Justification">The justification.</param>
public sealed record ExtendDsarRequestCommand(Guid Id, int? Days, string? Justification) : ICommand<DsarRequestDto>, ITransactionalRequest;
