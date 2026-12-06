// <copyright file="ExtendRfqDeadlineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Moves the submission deadline of an RFQ later (Laravel "ExtendRfqDeadlineCommand").
/// </summary>
/// <param name="Id">The RFQ.</param>
/// <param name="SubmissionDeadline">The new deadline, if sent.</param>
public sealed record ExtendRfqDeadlineCommand(Guid Id, DateTime? SubmissionDeadline) : ICommand<RfqDto>, ITransactionalRequest;
