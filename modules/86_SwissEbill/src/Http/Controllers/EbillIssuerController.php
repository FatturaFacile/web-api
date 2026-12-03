<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\SwissEbill\Application\Commands\RotateEbillWebhookSecretHandler;
use Modules\SwissEbill\Application\Commands\SaveEbillSettingsCommand;
use Modules\SwissEbill\Application\Commands\SaveEbillSettingsHandler;
use Modules\SwissEbill\Application\Commands\TestEbillConnectionCommand;
use Modules\SwissEbill\Application\Commands\TestEbillConnectionHandler;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;
use Modules\SwissEbill\Http\Controllers\Concerns\InteractsWithEbill;
use Modules\SwissEbill\Http\Requests\NoInputRequest;
use Modules\SwissEbill\Http\Requests\SaveEbillIssuerRequest;
use Modules\SwissEbill\Http\Resources\EbillSettingResource;
use Modules\SwissEbill\Models\EbillSetting;
use OpenApi\Attributes as OA;

/**
 * The issuers (billers) of a company: each has its own biller id, provider, credentials and webhook. The default issuer is used
 * whenever an invoice is sent without naming one; the settings endpoints keep working on the default issuer.
 */
final class EbillIssuerController extends Controller
{
    use ApiResponse;
    use InteractsWithEbill;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(private readonly EbillSettingRepositoryInterface $settings) {}

    #[OA\Get(path: '/api/v1/swiss-ebill/issuers', operationId: 'swissEbillListIssuers', summary: 'List the eBill issuers of the company (the default issuer first)', security: self::SECURITY, tags: ['Swiss eBill'], responses: [new OA\Response(response: 200, description: 'Issuers (secrets are never returned)')])]
    public function index(): JsonResponse
    {
        Gate::authorize('viewAny', EbillSetting::class);

        return $this->successResponse(EbillSettingResource::collection($this->settings->all()), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/swiss-ebill/issuers/{id}', operationId: 'swissEbillShowIssuer', summary: 'Show an eBill issuer', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Issuer'), new OA\Response(response: 404, description: 'Unknown issuer')])]
    public function show(string $id): JsonResponse
    {
        Gate::authorize('viewAny', EbillSetting::class);

        return $this->successResponse(new EbillSettingResource($this->find($id)), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/swiss-ebill/issuers', operationId: 'swissEbillCreateIssuer', summary: 'Add an eBill issuer to the company', security: self::SECURITY, tags: ['Swiss eBill'], responses: [new OA\Response(response: 201, description: 'Issuer created')])]
    public function store(SaveEbillIssuerRequest $request, SaveEbillSettingsHandler $handler): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);

        $issuer = $handler->create(new SaveEbillSettingsCommand($request->validated(), $this->userId()));

        return $this->createdResponse(new EbillSettingResource($issuer), $this->message('issuer_created'));
    }

    #[OA\Put(path: '/api/v1/swiss-ebill/issuers/{id}', operationId: 'swissEbillUpdateIssuer', summary: 'Save the settings of an eBill issuer', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Issuer saved')])]
    public function update(string $id, SaveEbillIssuerRequest $request, SaveEbillSettingsHandler $handler): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);

        $issuer = $handler->handle(new SaveEbillSettingsCommand($request->validated(), $this->userId(), $this->find($id)->id));

        return $this->successResponse(new EbillSettingResource($issuer), $this->message('saved'));
    }

    #[OA\Post(path: '/api/v1/swiss-ebill/issuers/{id}/make-default', operationId: 'swissEbillMakeDefaultIssuer', summary: 'Make an issuer the default one', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Default issuer changed')])]
    public function makeDefault(string $id, NoInputRequest $request): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);

        return $this->successResponse(new EbillSettingResource($this->settings->makeDefault($this->find($id))), $this->message('issuer_default_set'));
    }

    #[OA\Delete(path: '/api/v1/swiss-ebill/issuers/{id}', operationId: 'swissEbillDeleteIssuer', summary: 'Delete an eBill issuer that has no transmissions and is not the default one', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Issuer deleted'), new OA\Response(response: 409, description: 'Default issuer or issuer in use')])]
    public function destroy(string $id): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);
        $issuer = $this->find($id);

        if ($issuer->is_default) {
            throw new EbillException('issuer_is_default', 'The default issuer cannot be deleted: make another issuer the default first.', 409);
        }

        if ($this->settings->hasTransmissions($issuer)) {
            throw new EbillException('issuer_in_use', 'This issuer has transmissions and cannot be deleted: disable it instead.', 409);
        }

        $this->settings->delete($issuer);

        return $this->successResponse(null, $this->message('issuer_deleted'));
    }

    #[OA\Post(path: '/api/v1/swiss-ebill/issuers/{id}/test-connection', operationId: 'swissEbillTestIssuerConnection', summary: 'Verify the gateway connection of an issuer', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'Connection result')])]
    public function testConnection(string $id, NoInputRequest $request, TestEbillConnectionHandler $handler): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);
        $issuer = $this->find($id);

        $result = $handler->handle(new TestEbillConnectionCommand($this->userId(), (string) $issuer->id));

        return $this->successResponse(['result' => $result->toArray(), 'settings' => new EbillSettingResource($issuer->refresh())], $this->message($result->isConnected() ? 'connection_ok' : 'connection_failed'));
    }

    #[OA\Post(path: '/api/v1/swiss-ebill/issuers/{id}/rotate-webhook-secret', operationId: 'swissEbillRotateIssuerWebhookSecret', summary: 'Issue a new webhook secret for an issuer (shown once)', security: self::SECURITY, tags: ['Swiss eBill'], parameters: [new OA\Parameter(name: 'id', in: 'path', required: true, schema: new OA\Schema(type: 'string', format: 'uuid'))], responses: [new OA\Response(response: 200, description: 'The new secret')])]
    public function rotateWebhookSecret(string $id, NoInputRequest $request, RotateEbillWebhookSecretHandler $handler): JsonResponse
    {
        Gate::authorize('create', EbillSetting::class);
        $issuer = $this->find($id);

        $secret = $handler->handle($this->userId(), (string) $issuer->id);

        return $this->successResponse(new EbillSettingResource($issuer->refresh(), $secret), $this->message('secret_rotated'));
    }

    private function find(string $id): EbillSetting
    {
        return $this->settings->forIssuer($id) ?? throw new EbillException('issuer_not_found', 'The eBill issuer does not exist.', 404);
    }
}
