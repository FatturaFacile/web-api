// <copyright file="IssueDropshipmentDdtCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Dropshipments;

/// <summary>
/// Issues the custom transport document of a dropshipment.
/// </summary>
/// <param name="Id">The dropshipment.</param>
/// <param name="Transport">The validated transport details.</param>
public sealed record IssueDropshipmentDdtCommand(Guid Id, DropshipTransportInput Transport) : ICommand<DropshipmentDto>, ITransactionalRequest;
