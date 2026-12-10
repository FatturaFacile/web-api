// <copyright file="AttachClmLinkedRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Clm.Links;

/// <summary>
/// Links a record of another module (subscription, blanket order, vendor bill, accrual) to a contract, or refreshes the link
/// when the record is linked already.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="ModuleCode">The module, see "ClmLinkedModules".</param>
/// <param name="LinkedEntityId">The record.</param>
/// <param name="SyncIndexation">Whether the contract indexation is passed on to the record (the default).</param>
public sealed record AttachClmLinkedRecordCommand(Guid Id, string? ModuleCode, Guid? LinkedEntityId, bool? SyncIndexation)
    : ICommand<ClmLinkedRecordDto>, ITransactionalRequest;
