<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\OpenApiInvoice\Application\Queries\OpenApiInvoiceQueries;
use Modules\OpenApiInvoice\Application\Services\CompanyConfigurationService;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Modules\OpenApiInvoice\Http\Controllers\Concerns\InteractsWithOpenApiInvoice;
use Modules\OpenApiInvoice\Http\Requests\NoInputRequest;
use Modules\OpenApiInvoice\Http\Requests\RegisterCallbacksRequest;
use Modules\OpenApiInvoice\Http\Requests\StoreConfigurationRequest;
use Modules\OpenApiInvoice\Http\Requests\SyncRequest;
use Modules\OpenApiInvoice\Http\Requests\UpdateAnnuaireRequest;
use Modules\OpenApiInvoice\Http\Requests\UpdateCashRegisterRequest;
use Modules\OpenApiInvoice\Http\Requests\UpdateConfigurationRequest;
use Modules\OpenApiInvoice\Http\Requests\UpdateStoreCashRegistersRequest;
use Modules\OpenApiInvoice\Http\Resources\ConfigurationResource;
use Modules\OpenApiInvoice\Models\OaiCompanyConfiguration;
use OpenApi\Attributes as OA;

/**
 * Company configurations registered at OpenAPI.com: /{IT|FR|DE|BE}-configurations, the Italian stores and cash registers, and the French Annuaire.
 */
final class ConfigurationController extends Controller
{
    use ApiResponse;
    use InteractsWithOpenApiInvoice;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/openapi-invoice/configurations', operationId: 'openapiInvoiceListConfigurations', summary: 'List the company configurations (local mirror), optionally of one country', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Configurations')])]
    public function index(OpenApiInvoiceQueries $queries): JsonResponse
    {
        Gate::authorize('viewAny', OaiCompanyConfiguration::class);

        return $this->paged($queries->configurations($this->filters(), $this->perPage()), ConfigurationResource::class);
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/configurations/sync', operationId: 'openapiInvoiceSyncConfigurations', summary: 'Mirror the remote company configurations (GET /{CC}-configurations)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 200, description: 'Synchronisation result')])]
    public function sync(SyncRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        Gate::authorize('create', OaiCompanyConfiguration::class);

        $country = $request->validated('country');

        return $this->successResponse($service->sync($country === null ? null : OpenApiCountry::from((string) $country)), $this->message('synced'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/configurations', operationId: 'openapiInvoiceCreateConfiguration', summary: 'Register a company at OpenAPI.com (POST /{CC}-configurations), binding the webhook callbacks', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], responses: [new OA\Response(response: 201, description: 'Registered configuration')])]
    public function store(StoreConfigurationRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        Gate::authorize('create', OaiCompanyConfiguration::class);

        $configuration = $service->create(OpenApiCountry::from((string) $request->validated('country')), $request->configuration(), (bool) $request->boolean('bind_callbacks', true));

        return $this->successResponse(new ConfigurationResource($configuration), $this->message('configuration_created'), 201);
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/configurations/{id}', operationId: 'openapiInvoiceShowConfiguration', summary: 'Show a company configuration', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Configuration')])]
    public function show(string $id, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('view', $configuration);

        return $this->successResponse(new ConfigurationResource($configuration), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/configurations/{id}/refresh', operationId: 'openapiInvoiceRefreshConfiguration', summary: 'Read the configuration again from the API (GET /{CC}-configurations/{fiscal_id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Refreshed configuration')])]
    public function refresh(string $id, NoInputRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse(new ConfigurationResource($service->refresh($configuration)), $this->message('refreshed'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/configurations/{id}', operationId: 'openapiInvoiceUpdateConfiguration', summary: 'Update a company configuration (PATCH /{CC}-configurations/{fiscal_id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Updated configuration')])]
    public function update(string $id, UpdateConfigurationRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse(new ConfigurationResource($service->update($configuration, $request->changes())), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/openapi-invoice/configurations/{id}', operationId: 'openapiInvoiceDeleteConfiguration', summary: 'Delete a company configuration (DELETE /{CC}-configurations/{fiscal_id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Deleted')])]
    public function destroy(string $id, NoInputRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('delete', $configuration);
        $service->delete($configuration);

        return $this->successResponse(null, $this->message('configuration_deleted'));
    }

    #[OA\Post(path: '/api/v1/openapi-invoice/configurations/{id}/callbacks', operationId: 'openapiInvoiceRegisterCallbacks', summary: 'Bind the event callbacks of the company to the webhook of this installation', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Configuration with its callbacks')])]
    public function registerCallbacks(string $id, RegisterCallbacksRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse(new ConfigurationResource($service->registerCallbacks($configuration, $request->validated('events'))), $this->message('callbacks_registered'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/configurations/{id}/stores/{storeId}', operationId: 'openapiInvoiceUpdateStoreCashRegisters', summary: 'Set the cash registers of a store (PATCH /IT-configurations/{fiscal_id}/stores/{store_id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'storeId', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Updated configuration')])]
    public function updateStore(string $id, string $storeId, UpdateStoreCashRegistersRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse(new ConfigurationResource($service->updateStoreCashRegisters($configuration, $storeId, (array) $request->validated('cash_registers'))), $this->message('saved'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/configurations/{id}/stores/{storeId}/cash-registers/{cashRegisterId}', operationId: 'openapiInvoiceUpdateCashRegister', summary: 'Rename a cash register (PATCH .../cash_registers/{cr_id})', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid')), new OA\Parameter(name: 'storeId', in: 'path', required: true, schema: new OA\Schema(type: 'string')), new OA\Parameter(name: 'cashRegisterId', in: 'path', required: true, schema: new OA\Schema(type: 'string'))], responses: [new OA\Response(response: 200, description: 'Updated configuration')])]
    public function updateCashRegister(string $id, string $storeId, string $cashRegisterId, UpdateCashRegisterRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse(new ConfigurationResource($service->updateCashRegisterLabel($configuration, $storeId, $cashRegisterId, (string) $request->validated('label'))), $this->message('saved'));
    }

    #[OA\Get(path: '/api/v1/openapi-invoice/configurations/{id}/annuaire', operationId: 'openapiInvoiceShowAnnuaire', summary: 'Show the French Annuaire registration (GET /FR-configurations/{fiscal_id}/annuaire)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Annuaire registration')])]
    public function annuaire(string $id, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('view', $configuration);

        return $this->successResponse($service->annuaire($configuration), $this->message('loaded'));
    }

    #[OA\Patch(path: '/api/v1/openapi-invoice/configurations/{id}/annuaire', operationId: 'openapiInvoiceUpdateAnnuaire', summary: 'Register at the French Annuaire with the mandate of the signatory (PATCH .../annuaire)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Annuaire registration')])]
    public function updateAnnuaire(string $id, UpdateAnnuaireRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);

        return $this->successResponse($service->updateAnnuaire($configuration, $request->annuaire()), $this->message('saved'));
    }

    #[OA\Delete(path: '/api/v1/openapi-invoice/configurations/{id}/annuaire', operationId: 'openapiInvoiceDeleteAnnuaire', summary: 'Withdraw the French Annuaire registration (DELETE .../annuaire)', security: self::SECURITY, tags: ['OpenAPI.com Invoice'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Withdrawn')])]
    public function destroyAnnuaire(string $id, NoInputRequest $request, CompanyConfigurationService $service): JsonResponse
    {
        $configuration = $service->find($id);
        Gate::authorize('update', $configuration);
        $service->deleteAnnuaire($configuration);

        return $this->successResponse(null, $this->message('annuaire_deleted'));
    }
}
