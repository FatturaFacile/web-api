// <copyright file="PurgeDataExportsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DataExport;

/// <summary>Removes the files past their retention and fails the runs that never ended.</summary>
public sealed record PurgeDataExportsCommand : ICommand<int>, ITransactionalRequest;
