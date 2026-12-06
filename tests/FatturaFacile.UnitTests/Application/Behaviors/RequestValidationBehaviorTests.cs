// <copyright file="RequestValidationBehaviorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.UnitTests.Application.Behaviors;

public sealed class RequestValidationBehaviorTests
{
    private readonly RecordingLogger<RequestValidationBehavior<CreateCompanyCommand, CompanyDto>> _logger = new();

    [Fact]
    public async Task Handle_NoValidators_CallsNext()
    {
        var behavior = new RequestValidationBehavior<CreateCompanyCommand, CompanyDto>([], _logger);
        var expected = new CompanyDto();

        var response = await behavior.Handle(new CreateCompanyCommand(), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public async Task Handle_ValidRequest_CallsNext()
    {
        var behavior = new RequestValidationBehavior<CreateCompanyCommand, CompanyDto>([new CreateCompanyCommandValidator()], _logger);
        var expected = new CompanyDto();
        var command = new CreateCompanyCommand { Code = "ACME", LegalName = "Acme SA" };

        var response = await behavior.Handle(command, _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
    }

    [Fact]
    public async Task Handle_InvalidRequest_ThrowsWithSnakeCaseFieldsAndDistinctMessages()
    {
        var duplicate = new InlineValidator<CreateCompanyCommand>();
        duplicate.RuleFor(c => c.LegalName).NotEmpty().WithMessage("required");
        var same = new InlineValidator<CreateCompanyCommand>();
        same.RuleFor(c => c.LegalName).NotEmpty().WithMessage("required");
        var behavior = new RequestValidationBehavior<CreateCompanyCommand, CompanyDto>([duplicate, same], _logger);
        var nextCalled = false;

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() => behavior.Handle(
            new CreateCompanyCommand { LegalName = string.Empty },
            _ =>
            {
                nextCalled = true;
                return Task.FromResult(new CompanyDto());
            },
            CancellationToken.None));

        Assert.False(nextCalled);
        Assert.Equal(RequestValidationException.ValidationFailed, exception.Code);
        Assert.Equal(["required"], exception.Errors["legal_name"]);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal(1002, entry.EventId);
    }

    [Fact]
    public async Task Handle_ResultWithNullFailure_IgnoresIt()
    {
        var result = new ValidationResult();
        result.Errors.Add(null!);
        var validator = new Mock<IValidator<CreateCompanyCommand>>();
        validator
            .Setup(v => v.ValidateAsync(It.IsAny<IValidationContext>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(result);
        var behavior = new RequestValidationBehavior<CreateCompanyCommand, CompanyDto>([validator.Object], _logger);
        var expected = new CompanyDto();

        var response = await behavior.Handle(new CreateCompanyCommand(), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
    }

    [Fact]
    public Task Handle_NullNext_Throws()
    {
        var behavior = new RequestValidationBehavior<CreateCompanyCommand, CompanyDto>([], _logger);

        return Assert.ThrowsAsync<ArgumentNullException>(() => behavior.Handle(new CreateCompanyCommand(), null!, CancellationToken.None));
    }
}
