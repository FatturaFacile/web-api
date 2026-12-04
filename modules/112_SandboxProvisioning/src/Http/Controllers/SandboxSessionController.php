<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Auth\LoginResponder;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SandboxProvisioning\Application\Commands\ResetSandboxToCleanSeedCommand;
use Modules\SandboxProvisioning\Application\Commands\SwitchDemoPersonaCommand;
use Modules\SandboxProvisioning\Application\Handlers\ResetSandboxToCleanSeedHandler;
use Modules\SandboxProvisioning\Application\Handlers\SwitchDemoPersonaHandler;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusHandler;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusQuery;
use Modules\SandboxProvisioning\Application\Queries\ListSinkholeLogsQuery;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Http\Controllers\Concerns\RespondsToSandboxErrors;
use Modules\SandboxProvisioning\Http\Requests\SwitchPersonaRequest;
use Modules\SandboxProvisioning\Http\Resources\SinkholeLogResource;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use OpenApi\Attributes as OA;

/**
 * What a user inside a sandbox does: reads the status of the sandbox (the SPA decides on it whether to show the demo banner), switches persona without
 * logging out, resets the data and reads what the sink-hole intercepted. Every action is refused for a tenant that is not a sandbox.
 */
final class SandboxSessionController extends Controller
{
    use RespondsToSandboxErrors;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly GetSandboxProvisioningStatusHandler $status,
        private readonly SwitchDemoPersonaHandler $personas,
        private readonly ResetSandboxToCleanSeedHandler $reset,
        private readonly LoginResponder $login,
    ) {}

    #[OA\Get(path: '/api/v1/sandbox/current', operationId: 'sandboxCurrentStatus', summary: 'Status of the sandbox of the active tenant, or is_sandbox false', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload')])]
    public function current(Request $request): JsonResponse
    {
        $tenantId = $this->tenants->getTenantId();
        $payload = $tenantId === null ? null : $this->status->handle(new GetSandboxProvisioningStatusQuery(
            tenantId: $tenantId,
            locale: $this->localeOf($request),
            activePersona: $this->activePersona((string) $request->user()?->getAuthIdentifier(), $tenantId),
        ));

        return $this->successResponse($payload ?? ['is_sandbox' => false]);
    }

    #[OA\Post(path: '/api/v1/sandbox/current/persona', operationId: 'sandboxSwitchPersona', summary: 'Switch the session to another persona of the sandbox without logging out', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Login payload of the persona plus the sandbox status')])]
    public function persona(SwitchPersonaRequest $request): JsonResponse
    {
        return $this->guarded(function () use ($request): JsonResponse {
            $tenantId = (string) $this->tenants->getTenantId();
            $persona = (string) $request->validated('persona');
            $resolved = $this->personas->handle(new SwitchDemoPersonaCommand($tenantId, $persona, (string) $request->user()?->getAuthIdentifier()));
            $payload = $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $resolved['environment']->id, locale: $this->localeOf($request), activePersona: $persona));

            return $this->login->respond(
                $request,
                $resolved['user'],
                $resolved['tenant'],
                $resolved['user']->tenants()->get(),
                LoginResponder::METHOD_PASSWORD,
                (bool) $request->boolean('token_mode'),
                ['sandbox' => $payload],
            );
        });
    }

    #[OA\Post(path: '/api/v1/sandbox/current/reset', operationId: 'sandboxCurrentReset', summary: 'Restore the sandbox to its clean seed state', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload')])]
    public function resetCurrent(Request $request): JsonResponse
    {
        return $this->guarded(function () use ($request): JsonResponse {
            $tenantId = (string) $this->tenants->getTenantId();
            $environment = $this->environmentOfTenant($tenantId);
            $this->reset->handle(new ResetSandboxToCleanSeedCommand($environment->id, $tenantId));

            return $this->successResponse(
                $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request), activePersona: $this->activePersona((string) $request->user()?->getAuthIdentifier(), $tenantId))),
                __('sandbox_provisioning.messages.reset'),
            );
        });
    }

    #[OA\Get(path: '/api/v1/sandbox/current/sinkhole-logs', operationId: 'sandboxCurrentSinkholeLogs', summary: 'Outbound traffic intercepted in the sandbox', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Page of intercepted messages')])]
    public function sinkholeLogs(Request $request, ListSinkholeLogsQuery $query): JsonResponse
    {
        return $this->guarded(function () use ($request, $query): JsonResponse {
            $environment = $this->environmentOfTenant((string) $this->tenants->getTenantId());
            $page = $query->handle($environment, is_string($request->query('channel')) ? $request->query('channel') : null, (int) $request->query('per_page', 25));

            return $this->successResponse(
                SinkholeLogResource::collection($page->getCollection())->resolve($request),
                meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
            );
        });
    }

    /**
     * @throws SandboxException when the active tenant is not a sandbox
     */
    private function environmentOfTenant(string $tenantId): SandboxEnvironment
    {
        $environment = $this->status->find(new GetSandboxProvisioningStatusQuery(tenantId: $tenantId));

        return $environment ?? throw SandboxException::notASandbox();
    }

    private function activePersona(string $userId, string $tenantId): ?string
    {
        $environment = $this->status->find(new GetSandboxProvisioningStatusQuery(tenantId: $tenantId));

        foreach ((array) ($environment?->metadata['personas'] ?? []) as $code => $persona) {
            if (($persona['user_id'] ?? null) === $userId) {
                return (string) $code;
            }
        }

        return null;
    }
}
