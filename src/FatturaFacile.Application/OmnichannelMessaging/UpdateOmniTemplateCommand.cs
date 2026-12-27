// <copyright file="UpdateOmniTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Changes a template; a changed approved text returns to draft.</summary>
/// <param name="Id">The template.</param>
/// <param name="Input">The members.</param>
public sealed record UpdateOmniTemplateCommand(Guid Id, OmniTemplateInput Input) : ICommand<OmniTemplateDto>, ITransactionalRequest;
