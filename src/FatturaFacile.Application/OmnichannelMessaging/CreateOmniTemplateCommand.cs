// <copyright file="CreateOmniTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Creates a template.</summary>
/// <param name="Input">The members.</param>
public sealed record CreateOmniTemplateCommand(OmniTemplateInput Input) : ICommand<OmniTemplateDto>, ITransactionalRequest;
