<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Tenancy\TenantContext;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SandboxProvisioning\Application\Commands\CloneTenantToMaskedSandboxCommand;
use Modules\SandboxProvisioning\Application\Commands\PurgeExpiredSandboxesCommand;
use Modules\SandboxProvisioning\Application\Commands\ResetSandboxToCleanSeedCommand;
use Modules\SandboxProvisioning\Application\Handlers\CloneTenantToMaskedSandboxHandler;
use Modules\SandboxProvisioning\Application\Handlers\PurgeExpiredSandboxesHandler;
use Modules\SandboxProvisioning\Application\Handlers\ResetSandboxToCleanSeedHandler;
use Modules\SandboxProvisioning\Application\Jobs\ProvisionDemoEnvironmentJob;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusHandler;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusQuery;
use Modules\SandboxProvisioning\Application\Queries\ListSandboxEnvironmentsQuery;
use Modules\SandboxProvisioning\Application\Queries\ListSinkholeLogsQuery;
use Modules\SandboxProvisioning\Application\Services\DemoTextRepository;
use Modules\SandboxProvisioning\Application\Services\SandboxStatusPresenter;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Http\Controllers\Concerns\RespondsToSandboxErrors;
use Modules\SandboxProvisioning\Http\Requests\CloneSandboxRequest;
use Modules\SandboxProvisioning\Http\Resources\SinkholeLogResource;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * Tenant administration of the staging sandboxes (Mod 105): clone the active production tenant with the personal data masked, list the sandboxes, read what
 * their sink-hole intercepted, reset or purge them. Owners and administrators of the production tenant only (module "sandbox_admin"); a sandbox belongs to the
 * tenant it was cloned from and to no other.
 */
final class SandboxAdminController extends Controller
{
    use RespondsToSandboxErrors;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly GetSandboxProvisioningStatusHandler $status,
        private readonly SandboxStatusPresenter $presenter,
        private readonly DemoTextRepository $texts,
    ) {}

    #[OA\Get(path: '/api/v1/sandbox/environments', operationId: 'sandboxEnvironmentList', summary: 'Staging sandboxes cloned from the active tenant', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'List of status payloads')])]
    public function index(Request $request, ListSandboxEnvironmentsQuery $query): JsonResponse
    {
        $locale = $this->localeOf($request);
        // The localized texts travel once: on the first item (and in meta.texts), not on every row of the list.
        $items = $query->handle((string) $this->tenants->getTenantId())
            ->values()
            ->map(fn (SandboxEnvironment $environment, int $index): array => $this->presenter->present($environment, $locale, null, $index === 0))
            ->all();

        return $this->successResponse($items, meta: ['locale' => $locale, 'texts' => $this->texts->texts($locale)]);
    }

    #[OA\Post(path: '/api/v1/sandbox/environments/clone', operationId: 'sandboxEnvironmentClone', summary: 'Clone the active tenant into a staging sandbox (PII masked by default)', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 202, description: 'Clone opened; poll its status')])]
    public function clone(CloneSandboxRequest $request, CloneTenantToMaskedSandboxHandler $handler): JsonResponse
    {
        return $this->guarded(function () use ($request, $handler): JsonResponse {
            $locale = $this->localeOf($request);
            $environment = $handler->open(new CloneTenantToMaskedSandboxCommand(
                sourceTenantId: (string) $this->tenants->getTenantId(),
                requestedByUserId: (string) $request->user()?->getAuthIdentifier(),
                maskPiiOnClone: $request->has('mask_pii_on_clone') ? $request->boolean('mask_pii_on_clone') : true,
                ttlHours: $request->filled('ttl_hours') ? (int) $request->input('ttl_hours') : null,
                locale: $locale,
            ));

            ProvisionDemoEnvironmentJob::dispatch($environment->id);

            return $this->successResponse(
                $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $locale)),
                __('sandbox_provisioning.messages.clone_opened'),
                Response::HTTP_ACCEPTED,
            );
        });
    }

    #[OA\Get(path: '/api/v1/sandbox/environments/{id}', operationId: 'sandboxEnvironmentShow', summary: 'Status of a staging sandbox', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload')])]
    public function show(Request $request, string $id): JsonResponse
    {
        return $this->guarded(fn (): JsonResponse => $this->successResponse(
            $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $this->owned($id)->id, locale: $this->localeOf($request))),
        ));
    }

    #[OA\Post(path: '/api/v1/sandbox/environments/{id}/reset', operationId: 'sandboxEnvironmentReset', summary: 'Reset a staging sandbox to a fresh masked copy of the tenant', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload')])]
    public function reset(Request $request, string $id, ResetSandboxToCleanSeedHandler $handler): JsonResponse
    {
        return $this->guarded(function () use ($request, $id, $handler): JsonResponse {
            $environment = $handler->handle(new ResetSandboxToCleanSeedCommand($this->owned($id)->id));

            return $this->successResponse(
                $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))),
                __('sandbox_provisioning.messages.reset'),
            );
        });
    }

    #[OA\Delete(path: '/api/v1/sandbox/environments/{id}', operationId: 'sandboxEnvironmentPurge', summary: 'Purge a staging sandbox now', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload of the purged sandbox')])]
    public function destroy(Request $request, string $id, PurgeExpiredSandboxesHandler $handler): JsonResponse
    {
        return $this->guarded(function () use ($request, $id, $handler): JsonResponse {
            $environment = $this->owned($id);
            $handler->handle(new PurgeExpiredSandboxesCommand(environmentId: $environment->id));

            return $this->successResponse(
                $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))),
                __('sandbox_provisioning.messages.purged'),
            );
        });
    }

    #[OA\Get(path: '/api/v1/sandbox/environments/{id}/sinkhole-logs', operationId: 'sandboxEnvironmentSinkholeLogs', summary: 'Outbound traffic intercepted in a staging sandbox', security: self::SECURITY, tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Page of intercepted messages')])]
    public function sinkholeLogs(Request $request, string $id, ListSinkholeLogsQuery $query): JsonResponse
    {
        return $this->guarded(function () use ($request, $id, $query): JsonResponse {
            $page = $query->handle($this->owned($id), is_string($request->query('channel')) ? $request->query('channel') : null, (int) $request->query('per_page', 25));

            return $this->successResponse(
                SinkholeLogResource::collection($page->getCollection())->resolve($request),
                meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
            );
        });
    }

    /**
     * The sandbox, if it was cloned from the active tenant. Anything else answers as an unknown sandbox, so the ids of other tenants cannot be probed.
     */
    private function owned(string $id): SandboxEnvironment
    {
        $environment = SandboxEnvironment::query()->find($id);

        if ($environment === null || $environment->source_production_tenant_id === null || $environment->source_production_tenant_id !== $this->tenants->getTenantId()) {
            throw SandboxException::notASandbox();
        }

        return $environment;
    }
}
