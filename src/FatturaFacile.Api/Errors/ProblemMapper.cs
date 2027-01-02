// <copyright file="ProblemMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.CustomerSatisfaction;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Exceptions;
using FluentValidation;

namespace FatturaFacile.Api.Errors;

/// <summary>
/// Maps exceptions to <see cref="ProblemDescriptor"/> values (400, 401, 403, 404, 409, 422, 503, 500).
/// </summary>
public static class ProblemMapper
{
    /// <summary>
    /// The code of an unexpected server error.
    /// </summary>
    public const string ServerError = "server_error";

    /// <summary>
    /// The code of a generic bad request.
    /// </summary>
    public const string BadRequest = "bad_request";

    /// <summary>
    /// Builds the descriptor of an exception.
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The descriptor.</returns>
    public static ProblemDescriptor FromException(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        // Endpoints that run a validator themselves answer as the validation of the pipeline does
        if (exception is ValidationException fluent)
        {
            exception = new RequestValidationException(fluent.Errors
                .GroupBy(failure => FieldNames.ToSnakeCase(failure.PropertyName), StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<string>)[.. group.Select(failure => failure.ErrorMessage).Distinct(StringComparer.Ordinal)],
                    StringComparer.Ordinal));
        }

        return exception switch
        {
            PeriodLockedException locked => FromDomain(locked, StatusCodes.Status409Conflict) with { Errors = locked.Errors },
            RequestValidationException validation => FromDomain(validation, StatusCodes.Status422UnprocessableEntity) with
            {
                Errors = validation.Errors,
                Extensions = validation.MessageKeys.Count == 0
                    ? null
                    : new Dictionary<string, object?>(StringComparer.Ordinal) { ["message_keys"] = validation.MessageKeys },
            },
            ValidationException thrown => FromException(FromFluentValidation(thrown)),
            FieldRuleViolationException rule => FromDomain(rule, StatusCodes.Status422UnprocessableEntity) with
            {
                Errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [rule.Field] = [rule.Message] },
            },
            BadRequestException badRequest => FromDomain(badRequest, StatusCodes.Status400BadRequest),
            UnauthenticatedException unauthenticated => FromDomain(unauthenticated, StatusCodes.Status401Unauthorized),
            ForbiddenAccessException forbidden => FromDomain(forbidden, StatusCodes.Status403Forbidden),
            EntityNotFoundException notFound => FromDomain(notFound, StatusCodes.Status404NotFound),
            ConflictException conflict => FromDomain(conflict, StatusCodes.Status409Conflict),
            UniqueConstraintViolationException unique => new ProblemDescriptor(StatusCodes.Status409Conflict, UniqueConstraintViolationException.ProblemCode, unique.Message),
            PaymentRequiredException payment => FromDomain(payment, StatusCodes.Status402PaymentRequired),
            GoneException gone => FromDomain(gone, StatusCodes.Status410Gone),
            PreconditionRequiredException precondition => FromDomain(precondition, StatusCodes.Status428PreconditionRequired),
            TooManyRequestsException tooMany => FromDomain(tooMany, StatusCodes.Status429TooManyRequests) with { RetryAfterSeconds = tooMany.RetryAfterSeconds },
            ServiceUnavailableException unavailable => FromDomain(unavailable, StatusCodes.Status503ServiceUnavailable) with { RetryAfterSeconds = unavailable.RetryAfterSeconds },
            UpstreamFailureException upstream => FromDomain(upstream, StatusCodes.Status502BadGateway),
            EbillPayloadInvalidException payload => FromDomain(payload, StatusCodes.Status422UnprocessableEntity) with
            {
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["violations"] = payload.Violations },
            },
            ShelfLifeViolationException shelfLife => FromDomain(shelfLife, shelfLife.Status) with
            {
                Extensions = new Dictionary<string, object?>(shelfLife.Payload, StringComparer.Ordinal) { ["severity"] = shelfLife.Severity, ["requires_override"] = shelfLife.Status != StatusCodes.Status403Forbidden },
            },
            AdventureParksRuleException park => FromDomain(park, StatusCodes.Status422UnprocessableEntity) with
            {
                Errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [park.Code] = [park.Message] },
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["context"] = park.Parameters },
            },
            PrintLayoutNotCompliantException layout => FromDomain(layout, StatusCodes.Status422UnprocessableEntity) with
            {
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["violations"] = layout.Violations },
            },
            RosterComplianceException roster => FromDomain(roster, StatusCodes.Status422UnprocessableEntity) with
            {
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["issues"] = roster.Issues },
            },
            OaiException oai => FromDomain(oai, oai.Status) with { DetailKey = "openapi_invoice.errors." + oai.Code, Extensions = oai.Extensions },
            OutboxProblemException outbox => FromDomain(outbox, outbox.Status) with
            {
                DetailKey = outbox.Code,
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["message_key"] = outbox.Code },
            },
            SurveyRuleException survey => FromDomain(survey, survey.Status) with
            {
                DetailKey = "customer_satisfaction.errors." + survey.Code,
                Extensions = new Dictionary<string, object?>(StringComparer.Ordinal) { ["params"] = survey.Parameters },
            },
            DomainException domain => FromDomain(domain, StatusCodes.Status422UnprocessableEntity),
            BadHttpRequestException badHttp => new ProblemDescriptor(badHttp.StatusCode, BadRequest, "The request is not valid."),
            _ => new ProblemDescriptor(StatusCodes.Status500InternalServerError, ServerError, "Server Error"),
        };
    }

    /// <summary>Turns a FluentValidation exception into the refusal of the request: handlers that check references throw it for the same invalid input.</summary>
    /// <param name="exception">The exception.</param>
    /// <returns>The refusal.</returns>
    private static RequestValidationException FromFluentValidation(ValidationException exception) =>
        new(exception.Errors
            .GroupBy(f => FieldNames.ToSnakeCase(f.PropertyName), StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<string>)[.. g.Select(f => f.ErrorMessage)], StringComparer.Ordinal));

    /// <summary>
    /// Describes a domain exception. The codes of the accounting periods are their own translation keys; the others are keys
    /// under "problems".
    /// </summary>
    /// <param name="exception">The exception.</param>
    /// <param name="status">The HTTP status.</param>
    /// <returns>The problem.</returns>
    private static ProblemDescriptor FromDomain(DomainException exception, int status) =>
        new(status, exception.Code, exception.Message)
        {
            Parameters = exception.Parameters,
            DetailKey = DetailKeyOf(exception.Code),
        };

    private static string? DetailKeyOf(string code)
    {
        if (code.StartsWith("period.", StringComparison.Ordinal))
        {
            return code;
        }

        // The supplier catalog and supplier portal codes are the seeded keys themselves.
        if (code.StartsWith("supplier_catalog.", StringComparison.Ordinal) || code.StartsWith("supplier_portal.errors.", StringComparison.Ordinal))
        {
            return code;
        }

        // The returnable items texts are the seeded "RTI.ERR." entries.
        if (code.StartsWith("rti.", StringComparison.Ordinal))
        {
            return "RTI.ERR." + code["rti.".Length..];
        }

        // The inventory optimization texts are the seeded "INVENTORY_OPTIMIZATION.ERR." entries.
        if (code.StartsWith("inventory_optimization.", StringComparison.Ordinal))
        {
            return "INVENTORY_OPTIMIZATION.ERR." + code["inventory_optimization.".Length..];
        }

        // The consignment stock texts are the seeded "CONSIGNMENT.ERR." entries.
        return code.StartsWith("consignment.", StringComparison.Ordinal) ? "CONSIGNMENT.ERR." + code["consignment.".Length..] : null;
    }
}
