<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\ConnectionDiagnostics;
use Modules\OpenApiInvoice\Application\Services\SettingsService;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiEnvironment;
use Modules\OpenApiInvoice\Domain\Support\ReceiptQueueWindow;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\SaveSettingsRequest;
use Modules\OpenApiInvoice\Http\Resources\SettingResource;
use Modules\OpenApiInvoice\Infrastructure\Gateways\HttpOpenApiInvoiceGateway;
use Modules\OpenApiInvoice\Models\OaiSetting;
use OpenApi\Attributes as OA;

/**
 * Connection of the company to OpenAPI.com Invoice: environment, bearer token, enabled countries, webhook secret, diagnostics,
 * the reference data the screens need and the dashboard counters.
 */
final class SettingsController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/settings', operationId: 'openapiInvoiceShowSettings', summary: 'Show the OpenAPI.com Invoice connection of the company (the token is never returned)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Settings')])]
    public function show(SettingsService $settings): JsonResponse
    {
        Gate::authorize('viewAny', OaiSetting::class);

        return $this->successResponse(new SettingResource($settings->currentOrCreate()), $this->message('loaded'));
    }

    #[OA\Put(path: '/api/v1/openapi-invoice/settings', operationId: 'openapiInvoiceSaveSettings', summary: 'Save the environment, token and enabled countries', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Saved settings')])]
    public function update(SaveSettingsRequest $request, SettingsService $settings): JsonResponse
    {
        Gate::authorize('create', OaiSetting::class);

        return $this->successResponse(new SettingResource($settings->update($request->validated())), $this->message('saved'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/settings/test-connection', operationId: 'openapiInvoiceTestConnection', summary: 'Connection diagnostics: reachability, authentication and latency per country', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Diagnostics result')])]
    public function testConnection(NoInputRequest $request, ConnectionDiagnostics $diagnostics, SettingsService $settings): JsonResponse
    {
        Gate::authorize('create', OaiSetting::class);

        $result = $diagnostics->run();

        return $this->successResponse(['result' => $result, 'settings' => new SettingResource($settings->currentOrCreate())], $this->message($result['status'] === 'connected' ? 'connection_ok' : 'connection_failed'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/settings/rotate-webhook-secret', operationId: 'openapiInvoiceRotateWebhookSecret', summary: 'Issue a new webhook secret (returned once); the callbacks must be bound again', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Settings with the new secret')])]
    public function rotateWebhookSecret(NoInputRequest $request, SettingsService $settings): JsonResponse
    {
        Gate::authorize('create', OaiSetting::class);

        $secret = $settings->rotateWebhookSecret();

        return $this->successResponse(new SettingResource($settings->currentOrCreate(), $secret), $this->message('secret_rotated'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/meta', operationId: 'openapiInvoiceMeta', summary: 'Reference data of the screens: countries, environments, callback events, store actions, receipt queue window', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Reference data')])]
    public function meta(): JsonResponse
    {
        Gate::authorize('viewAny', OaiSetting::class);

        return $this->successResponse([
            'countries' => OpenApiCountry::values(),
            'configurable_countries' => OpenApiCountry::configurable(),
            'environments' => OpenApiEnvironment::values(),
            'callback_events' => array_combine(OpenApiCountry::configurable(), array_map(static fn (string $country): array => OpenApiCountry::from($country)->callbackEvents(), OpenApiCountry::configurable())),
            'store_actions' => HttpOpenApiInvoiceGateway::STORE_ACTIONS,
            'receipt_queue_window' => ReceiptQueueWindow::describe(),
        ], $this->message('loaded'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/dashboard', operationId: 'openapiInvoiceDashboard', summary: 'Counters of invoices, receipts, callbacks and API calls', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Dashboard')])]
    public function dashboard(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiSetting::class);

        return $this->successResponse($queries->dashboard(), $this->message('loaded'));
    }
}
