// <copyright file="ApiHostRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.RateLimiting;
using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BusinessIntelligence;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.ConsignmentStock;
using FatturaFacile.Api.CustomerSatisfaction;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.DataExport;
using FatturaFacile.Api.Documentation;
using FatturaFacile.Api.Errors;
using FatturaFacile.Api.Health;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Localization;
using FatturaFacile.Api.MasterData;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Observability;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Outbox;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Realtime;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Siem;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FiscalEngine;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.ManufacturingMes;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure;
using FatturaFacile.Infrastructure.Iam;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Outbox;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;

namespace FatturaFacile.Api.Hosting;

/// <summary>
/// Service registration of the API host.
/// </summary>
public static class ApiHostRegistration
{
    /// <summary>
    /// Registers the application, infrastructure and HTTP services of the host.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The builder.</returns>
    public static WebApplicationBuilder AddApiHost(this WebApplicationBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        var services = builder.Services;
        var configuration = builder.Configuration;

        _ = services.AddSerilog((provider, logger) => logger
            .ReadFrom.Configuration(configuration)
            .ReadFrom.Services(provider)
            .Enrich.FromLogContext());

        _ = services.AddApplication(options => configuration.GetSection("Application").Bind(options));
        _ = services.AddInfrastructure(configuration);
        _ = services.Configure<ApiKeyOptions>(configuration.GetSection(ApiKeyOptions.SectionName));
        _ = services.AddSingleton<ApiKeyRateLimiter>();
        _ = services.AddSingleton<OpenApiSpecProvider>();
        _ = services.AddOptions<PaymentGatewayOptions>()
            .Configure<IHostEnvironment>((options, environment) => options.AllowLocalProvider = environment.IsDevelopment() || environment.IsEnvironment("Testing"));
        _ = services.Configure<MesIntegrationOptions>(configuration.GetSection(MesIntegrationOptions.SectionName));
        _ = services.Configure<TenancyOptions>(configuration.GetSection(TenancyOptions.SectionName));
        _ = services.Configure<FiscalEngineOptions>(configuration.GetSection(FiscalEngineOptions.SectionName));
        var production = builder.Environment.IsProduction();
        _ = services.PostConfigure<SwissEbillOptions>(options => options.AllowSandboxSimulator ??= !production);
        _ = services.PostConfigure<PagoPaOptions>(options => options.AllowSandbox ??= !production);
        _ = services.AddHttpContextAccessor();
        _ = services.AddScoped<HttpCurrentUserService>();
        _ = services.Replace(ServiceDescriptor.Scoped<ICurrentUserService>(provider => provider.GetRequiredService<HttpCurrentUserService>()));
        _ = services.AddScoped<IActingUser>(provider => provider.GetRequiredService<HttpCurrentUserService>());
        _ = services.Replace(ServiceDescriptor.Scoped<IImpersonationContext>(provider => provider.GetRequiredService<HttpCurrentUserService>()));

        AddIdentity(services, configuration);
        AddDocumentation(services, configuration);
        AddErrorHandling(services);
        AddWebApi(services);
        AddCrossOrigin(services, configuration);
        AddRealtime(services);
        AddRateLimiting(services, configuration);
        _ = services.AddSiemApi(configuration);
        _ = services.AddObservabilityApi(configuration);
        AddLocalization(services);
        AddForwardedHeaders(services, configuration);

        _ = services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), tags: [HealthCheckResponseWriter.LiveTag])
            .AddInfrastructureHealthChecks()
            .AddCheck<OutboxRelayHealthCheck>(OutboxRelayHealthCheck.Name, tags: [HealthCheckResponseWriter.ReadyTag]);
        AddOutboxRelay(services, configuration);
        return builder;
    }

    private static void AddOutboxRelay(IServiceCollection services, IConfiguration configuration)
    {
        _ = services.AddOptions<OutboxOptions>()
            .Bind(configuration.GetSection(OutboxOptions.SectionName))
            .Validate(o => o.BatchSize > 0 && o.MaxPassesPerRun > 0 && o.MaxRetries >= 0, "The Outbox settings need positive sizes and no negative retries.")
            .Validate(o => o.PollingInterval > TimeSpan.Zero && o.LeaseDuration > TimeSpan.Zero, "The Outbox settings need a positive polling interval and lease.")
            .Validate(o => o.BaseRetryDelay > TimeSpan.Zero && o.MaxRetryDelay >= o.BaseRetryDelay, "The Outbox retry delays need to be positive and ordered.")
            .ValidateOnStart();
        _ = services.AddScoped<ICorrelationIdProvider, HttpCorrelationIdProvider>();
        _ = services.AddHostedService<OutboxRelayHostedService>();
    }

    private static void AddIdentity(IServiceCollection services, IConfiguration configuration)
    {
        _ = services.AddOptions<AuthSettings>().Bind(configuration.GetSection(AuthSettings.SectionName));
        var settings = configuration.GetSection(AuthSettings.SectionName).Get<AuthSettings>() ?? new AuthSettings();

        _ = services.AddIdentityApiEndpoints<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedAccount = true;
                options.Password.RequiredLength = 12;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddClaimsPrincipalFactory<ApplicationUserClaimsPrincipalFactory>();
        _ = services.AddScoped<IUserConfirmation<ApplicationUser>, ActiveUserConfirmation>();
        _ = services.Replace(ServiceDescriptor.Scoped<IUserStore<ApplicationUser>, ProtectedUserStore>());
        _ = services.Replace(ServiceDescriptor.Scoped<IPasswordHasher<ApplicationUser>, HybridPasswordHasher>());
        _ = services.AddScoped<IClientInfo, HttpClientInfo>();
        _ = services.AddScoped<ICurrentDevice, HttpCurrentDevice>();
        _ = services.AddScoped<IMobileTokenIssuer, MobileBearerTokenIssuer>();
        _ = services.AddScoped<IMobileCredentialGateway, IdentityMobileCredentialGateway>();

        // A password change or a reset rotates the security stamp: cookie sessions must notice at the next request.
        _ = services.Configure<SecurityStampValidatorOptions>(options => options.ValidationInterval = TimeSpan.Zero);

        _ = services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.Name = AuthSettings.SessionCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.Path = "/";
            options.ExpireTimeSpan = TimeSpan.FromMinutes(settings.SessionLifetimeMinutes);
            options.SlidingExpiration = true;
            options.Events.OnRedirectToLogin = context => WriteStatus(context.HttpContext, StatusCodes.Status401Unauthorized);
            options.Events.OnRedirectToAccessDenied = context => WriteStatus(context.HttpContext, StatusCodes.Status403Forbidden);
        });

        _ = services.Configure<BearerTokenOptions>(IdentityConstants.BearerScheme, options =>
        {
            options.BearerTokenExpiration = TimeSpan.FromMinutes(settings.AccessTokenLifetimeMinutes);
            options.RefreshTokenExpiration = TimeSpan.FromDays(settings.RefreshTokenLifetimeDays);
            options.Events.OnMessageReceived = ImpersonationCookie.ReadAsync;
        });

        _ = services.AddAntiforgery(options =>
        {
            options.HeaderName = AuthSettings.XsrfHeaderName;
            options.Cookie.Name = AuthSettings.AntiforgeryCookieName;
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.SuppressXFrameOptionsHeader = true;
        });
        _ = services.AddScoped<XsrfCookieIssuer>();
        _ = services.AddScoped<SignInIssuer>();
        _ = services.AddScoped<Application.Iam.Impersonation.IImpersonationTokenIssuer, ImpersonationTokenIssuer>();
        _ = services.AddScoped<ISamlServiceProviderUrls, HttpSamlServiceProviderUrls>();

        _ = services.AddScoped<IAuthorizationHandler, ModuleAccessHandler>();
        _ = services.AddSingleton<IAuthorizationMiddlewareResultHandler, ProblemAuthorizationResultHandler>();
        _ = services.AddSingleton<BiSnapshotRunner>();
        _ = services.AddHostedService<BiSnapshotHostedService>();
        _ = services.AddHostedService<MdmBatchHostedService>();
        _ = services.AddSingleton<QmcScheduleRunner>();
        _ = services.AddHostedService<QmcScheduleHostedService>();
        _ = services.AddHostedService<FatturaFacile.Api.Crm.CrmAutomationHostedService>();
        _ = services.AddSingleton<CmmsScheduleRunner>();
        _ = services.AddHostedService<CmmsScheduleHostedService>();
        _ = services.AddSingleton<CertifiedMailRunner>();
        _ = services.AddHostedService<CertifiedMailHostedService>();
        _ = services.AddSingleton<KpiSnapshotRunner>();
        _ = services.AddHostedService<KpiSnapshotHostedService>();
        _ = services.AddSingleton<VendorRatingRunner>();
        _ = services.AddHostedService<VendorRatingHostedService>();
        _ = services.AddSingleton<SelfBillingRunner>();
        _ = services.AddHostedService<SelfBillingHostedService>();
        _ = services.AddSingleton<WorkflowClockRunner>();
        _ = services.AddHostedService<WorkflowClockHostedService>();
        _ = services.AddSingleton<ExportScheduleRunner>();
        _ = services.AddHostedService<ExportScheduleHostedService>();
        _ = services.AddSingleton<DataExportRunner>();
        _ = services.AddSingleton<PlatformScalability.PlatformTaskRunner>();
        _ = services.AddHostedService<PlatformScalability.PlatformTaskHostedService>();
        _ = services.AddHostedService<DataExportHostedService>();
        _ = services.AddSingleton<WebhookDeliveryRunner>();
        _ = services.AddHostedService<WebhookDeliveryHostedService>();
        _ = services.AddSingleton<SdsDispatchRunner>();
        _ = services.AddHostedService<SdsDispatchHostedService>();
        _ = services.AddSingleton<ConsignmentDeadlineRunner>();
        _ = services.AddHostedService<ConsignmentDeadlineHostedService>();
        _ = services.AddSingleton<SurveyWorkerRunner>();
        _ = services.AddHostedService<SurveyHostedService>();
        _ = services.AddSingleton<Crm.CrmActivityReminderRunner>();
        _ = services.AddHostedService<Crm.CrmActivityReminderHostedService>();
        _ = services.AddSingleton<OaiTransmissionRunner>();
        _ = services.AddHostedService<OaiTransmissionHostedService>();
        _ = services.AddSingleton<CollaborationWorkspace.CollaborationWorkspaceRunner>();
        _ = services.AddHostedService<CollaborationWorkspace.CollaborationWorkspaceHostedService>();
        _ = services.AddSingleton<OmnichannelMessaging.OmniFallbackRunner>();
        _ = services.AddHostedService<OmnichannelMessaging.OmniFallbackHostedService>();
        _ = services.AddSingleton<PlatformNotifications.NotificationWorker>();
        _ = services.AddHostedService<PlatformNotifications.NotificationHostedService>();
        _ = services.AddSingleton<Communication.CampaignScheduleRunner>();
        _ = services.AddHostedService<Communication.CampaignScheduleHostedService>();
        _ = services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.PlatformAdmin, policy => policy
                .RequireAuthenticatedUser()
                .RequireClaim(FatturaFacileClaimTypes.IsPlatformAdmin, "true"));
    }

    private static void AddDocumentation(IServiceCollection services, IConfiguration configuration)
    {
        _ = services.Configure<ApiDocumentationSettings>(configuration.GetSection(ApiDocumentationSettings.SectionName));
        _ = services.Configure<WebsiteSettings>(configuration.GetSection(WebsiteSettings.SectionName));
        _ = services.AddSingleton<ApiDocumentationPage>();
        _ = services.AddSingleton<IAuthorizationHandler, ApiDocumentationHandler>();
        _ = services.AddAuthorizationBuilder()
            .AddPolicy(AuthorizationPolicies.ApiDocumentation, policy => policy.AddRequirements(new ApiDocumentationRequirement()));
    }

    private static void AddErrorHandling(IServiceCollection services)
    {
        _ = services.AddProblemDetails();
        _ = services.AddExceptionHandler<ProblemDetailsExceptionHandler>();
        _ = services.AddScoped<ProblemResponseWriter>();
        _ = services.AddScoped<Operations.ResourceMessages>();
    }

    private static void AddWebApi(IServiceCollection services)
    {
        _ = services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
                options.JsonSerializerOptions.DictionaryKeyPolicy = null;
            })
            .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = InvalidModelStateResponseFactory.Create)
            .AddMvcOptions(options =>
            {
                _ = options.Filters.Add<EmptyFormResourceFilter>();

                foreach (var command in ContractAuthoringBinding.CommandsCompletedByTheRoute)
                {
                    options.ModelMetadataDetailsProviders.Add(new SuppressChildValidationMetadataProvider(command));
                }
            });

        _ = services.AddApiVersioning(options =>
            {
                options.ReportApiVersions = true;
                options.ApiVersionReader = new UrlSegmentApiVersionReader();
            })
            .AddMvc()
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });

        // The OpenAPI document reads the minimal API options, not the ones of the controllers.
        _ = services.ConfigureHttpJsonOptions(ApiContractJson.Configure);
        _ = services.AddOpenApi("v1", options => options.CreateSchemaReferenceId = OpenApiSchemaIds.Create);
        OpenApiXmlCommentCache.Prime();
    }

    private static void AddRealtime(IServiceCollection services)
    {
        // Scale-out extension point: chain a backplane (for example AddStackExchangeRedis) on this builder when running several instances.
        _ = services.AddSignalR()
            .AddJsonProtocol(options =>
            {
                // The hub contract is camelCase (the REST API itself is snake_case); dictionary keys are sent as-is.
                options.PayloadSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.PayloadSerializerOptions.DictionaryKeyPolicy = null;
            });
        _ = services.AddSingleton<IRealtimePublisher, SignalRRealtimePublisher>();
    }

    private static void AddCrossOrigin(IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? new CorsSettings();
        _ = services.Configure<CorsSettings>(configuration.GetSection(CorsSettings.SectionName));
        _ = services.AddCors(options => options.AddPolicy(CorsSettings.PolicyName, policy => policy
            .WithOrigins([.. settings.AllowedOrigins])
            .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
            .WithHeaders([.. CorsSettings.AllowedHeaders])
            .WithExposedHeaders([.. CorsSettings.ExposedHeaders])
            .AllowCredentials()
            .SetPreflightMaxAge(TimeSpan.FromHours(1))));
    }

    private static void AddRateLimiting(IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(RateLimitingSettings.SectionName).Get<RateLimitingSettings>() ?? new RateLimitingSettings();
        _ = services.AddRateLimiter(options =>
        {
            options.OnRejected = (context, _) =>
            {
                var problem = new ProblemDescriptor(StatusCodes.Status429TooManyRequests, "too_many_requests", "Too many requests. Retry later.")
                {
                    RetryAfterSeconds = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter) ? (int)Math.Ceiling(retryAfter.TotalSeconds) : 60,
                };
                var writer = context.HttpContext.RequestServices.GetRequiredService<ProblemResponseWriter>();
                return new ValueTask(writer.WriteAsync(context.HttpContext, problem));
            };

            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
                RateLimitPartition.GetFixedWindowLimiter(PartitionKey(context), _ => Window(settings.PermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.AuthPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("auth:" + ClientAddress(context), _ => Window(settings.AuthPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.RfqPortalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("rfq-portal:" + ClientAddress(context), _ => Window(settings.RfqPortalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SupplierPortalAuthPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("supplier-portal-auth:" + ClientAddress(context), _ => Window(settings.SupplierPortalAuthPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SupplierPortalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("supplier-portal:" + ClientAddress(context), _ => Window(settings.SupplierPortalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SdiWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("sdi-webhook:" + ClientAddress(context), _ => Window(settings.SdiWebhookPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ArubaWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("aruba-webhook:" + ClientAddress(context), _ => Window(settings.ArubaWebhookPermitsPerMinute)));

            // A source has its own allowance per client; the web-to-lead addresses share one, so that guessed tokens
            // do not open a new allowance each.
            _ = options.AddPolicy(RateLimitingSettings.CrmLeadWebhookPolicy, context =>
                context.Request.RouteValues.TryGetValue("sourceId", out var source)
                    ? RateLimitPartition.GetFixedWindowLimiter(
                        $"crm-lead-webhook:{Convert.ToString(source, CultureInfo.InvariantCulture)?.ToUpperInvariant()}:{ClientAddress(context)}",
                        _ => Window(settings.CrmLeadWebhookPermitsPerMinute))
                    : RateLimitPartition.GetFixedWindowLimiter("crm-web-to-lead:" + ClientAddress(context), _ => Window(settings.CrmWebToLeadPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SiemTelemetryPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("siem-telemetry:" + PartitionKey(context), _ => Window(settings.SiemTelemetryPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SiemPublicTelemetryPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("siem-telemetry-public:" + ClientAddress(context), _ => Window(settings.SiemPublicTelemetryPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.HealthPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("health:" + ClientAddress(context), _ => Window(settings.HealthPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.PublicStatusPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("public-status:" + ClientAddress(context), _ => Window(settings.PublicStatusPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.MetricsScrapePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("metrics-scrape:" + ClientAddress(context), _ => Window(settings.MetricsScrapePermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.AcademyVerificationPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("academy-verify:" + ClientAddress(context), _ => Window(settings.AcademyVerificationPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.AssociationPublicPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("association-public:" + ClientAddress(context), _ => Window(settings.AssociationPublicPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.AssociationEnrolmentPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("association-enrolment:" + ClientAddress(context), _ => Window(settings.AssociationEnrolmentPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.AssociationPaymentPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("association-payment:" + ClientAddress(context), _ => Window(settings.AssociationPaymentPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ParkWaiverPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("park-waiver:" + ClientAddress(context), _ => Window(settings.ParkWaiverPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ChildcareFamilyPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("childcare-family:" + ClientAddress(context), _ => Window(settings.ChildcareFamilyPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.DockPublicPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("dock-public:" + ClientAddress(context), _ => Window(settings.DockPublicPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SurveyPublicPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("survey-public:" + ClientAddress(context), _ => Window(settings.SurveyPublicPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.CareersPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("careers:" + ClientAddress(context), _ => Window(settings.CareersPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.DictionaryPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("i18n-dictionary:" + ClientAddress(context), _ => Window(settings.DictionaryPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SensitiveSystemPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("sensitive-system:" + PartitionKey(context), _ => Window(settings.SensitiveSystemPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.DssExportPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("dss-export:" + PartitionKey(context), _ => Window(settings.DssExportPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ReportDownloadPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("report-download:" + ClientAddress(context), _ => Window(settings.ReportDownloadPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.SupportBootstrapPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("support-bootstrap:" + ClientAddress(context), _ => Window(settings.SupportBootstrapPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.QuoteSignaturePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("quote-signature:" + ClientAddress(context), _ => Window(settings.QuoteSignaturePermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.PayslipPortalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("payslip-portal:" + ClientAddress(context), _ => Window(settings.PayslipPortalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.CustomsPortalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("customs-portal:" + ClientAddress(context), _ => Window(settings.CustomsPortalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.WorkflowRemoteApprovalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("workflow-remote-approval:" + ClientAddress(context), _ => Window(settings.WorkflowRemoteApprovalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ElectronicSignaturePortalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("electronic-signature-portal:" + ClientAddress(context), _ => Window(settings.ElectronicSignaturePortalPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ElectronicSignatureChallengePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("electronic-signature-challenge:" + ClientAddress(context), _ => Window(settings.ElectronicSignatureChallengePermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ElectronicSignatureWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("electronic-signature-webhook:" + ClientAddress(context), _ => Window(settings.ElectronicSignatureWebhookPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.OcrCapturePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ocr-capture:" + ClientAddress(context), _ => Window(settings.OcrCapturePermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.OcrSourcePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ocr-source:" + ClientAddress(context), _ => Window(settings.OcrSourcePermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.OcrInboundEmailPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ocr-inbound-email:" + ClientAddress(context), _ => Window(settings.OcrInboundEmailPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.ReportTrackingPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("report-tracking:" + ClientAddress(context), _ => Window(settings.ReportTrackingPermitsPerMinute)));

            _ = options.AddPolicy(RateLimitingSettings.EbillWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ebill-webhook:" + ClientAddress(context), _ => Window(settings.EbillWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.FiscalTerminalCallbackPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("fiscal-terminal-callback:" + ClientAddress(context), _ => Window(settings.FiscalTerminalCallbackPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.EbillHubWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ebill-hub-webhook:" + ClientAddress(context), _ => Window(settings.EbillHubWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.PagoPaWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("pagopa-webhook:" + ClientAddress(context), _ => Window(settings.PagoPaWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.CommunicationInboundWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("communication-inbound-webhook:" + ClientAddress(context), _ => Window(settings.CommunicationInboundWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.OmnichannelWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("omnichannel-webhook:" + ClientAddress(context), _ => Window(settings.OmnichannelWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.CollaborationWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("collaboration-webhook:" + ClientAddress(context), _ => Window(settings.CollaborationWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.OmnichannelMediaPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("omnichannel-media:" + ClientAddress(context), _ => Window(settings.OmnichannelMediaPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.PaymentLinkWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("payment-link-webhook:" + ClientAddress(context), _ => Window(settings.PaymentLinkWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.EcommerceWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("ecommerce-webhook:" + ClientAddress(context), _ => Window(settings.EcommerceWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.OpenApiInvoiceWebhookPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("openapi-invoice-webhook:" + ClientAddress(context), _ => Window(settings.OpenApiInvoiceWebhookPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.ManufacturingMachinePolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("manufacturing-machine:" + ClientAddress(context), _ => Window(settings.ManufacturingMachinePermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.AttendanceTerminalPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("attendance-terminal:" + ClientAddress(context), _ => Window(settings.AttendanceTerminalPermitsPerMinute)));
            _ = options.AddPolicy(RateLimitingSettings.WmsVlmCallbackPolicy, context =>
                RateLimitPartition.GetFixedWindowLimiter("wms-vlm-callback:" + ClientAddress(context), _ => Window(settings.WmsVlmCallbackPermitsPerMinute)));
        });
    }

    private static void AddLocalization(IServiceCollection services)
    {
        _ = services.Configure<RequestLocalizationOptions>(options =>
        {
            var cultures = LocaleCode.Supported.Select(locale => new CultureInfo(locale.Value)).ToList();
            options.DefaultRequestCulture = new RequestCulture(LocaleCode.Default.Value);
            options.SupportedCultures = cultures;
            options.SupportedUICultures = cultures;
            options.RequestCultureProviders = [new LocaleRequestCultureProvider(), new AcceptLanguageHeaderRequestCultureProvider()];
        });
    }

    private static void AddForwardedHeaders(IServiceCollection services, IConfiguration configuration)
    {
        var knownProxies = configuration.GetSection("ForwardedHeaders:KnownProxies").Get<string[]>() ?? [];
        _ = services.Configure<ForwardedHeadersOptions>(options =>
        {
            // TLS terminates at the reverse proxy: the scheme must be restored for Secure cookies and antiforgery.
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            foreach (var proxy in knownProxies)
            {
                options.KnownProxies.Add(IPAddress.Parse(proxy));
            }
        });
    }

    private static FixedWindowRateLimiterOptions Window(int permits) => new()
    {
        PermitLimit = Math.Max(1, permits),
        Window = TimeSpan.FromMinutes(1),
        QueueLimit = 0,
    };

    private static string PartitionKey(HttpContext context) =>
        context.User.FindFirstValue(ClaimTypes.NameIdentifier) is { } userId ? "user:" + userId : "ip:" + ClientAddress(context);

    private static string ClientAddress(HttpContext context) => context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static Task WriteStatus(HttpContext context, int status)
    {
        context.Response.StatusCode = status;
        return Task.CompletedTask;
    }
}
