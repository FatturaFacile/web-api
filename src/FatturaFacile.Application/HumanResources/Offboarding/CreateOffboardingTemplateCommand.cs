// <copyright file="CreateOffboardingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Creates a list of offboarding tasks; a task of code asset_return is repeated for each asset of the leaving employee.</summary>
public sealed record CreateOffboardingTemplateCommand : OffboardingTemplateFields, ICommand<OnboardingTemplateDto>, ITransactionalRequest;
