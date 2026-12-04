<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Services\Auth\LoginResponder;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\SandboxProvisioning\Application\Commands\SwitchDemoPersonaCommand;
use Modules\SandboxProvisioning\Application\Handlers\SwitchDemoPersonaHandler;
use Modules\SandboxProvisioning\Application\Jobs\ProvisionDemoEnvironmentJob;
use Modules\SandboxProvisioning\Application\Queries\GetDemoCatalogQuery;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusHandler;
use Modules\SandboxProvisioning\Application\Queries\GetSandboxProvisioningStatusQuery;
use Modules\SandboxProvisioning\Application\Services\SandboxEnvironmentService;
use Modules\SandboxProvisioning\Domain\Enums\DemoPersona;
use Modules\SandboxProvisioning\Domain\Enums\EnvironmentStatus;
use Modules\SandboxProvisioning\Domain\Exceptions\SandboxException;
use Modules\SandboxProvisioning\Http\Controllers\Concerns\RespondsToSandboxErrors;
use Modules\SandboxProvisioning\Http\Requests\LaunchDemoRequest;
use Modules\SandboxProvisioning\Http\Requests\StartDemoSessionRequest;
use Modules\SandboxProvisioning\Models\SandboxEnvironment;
use OpenApi\Attributes as OA;
use Symfony\Component\HttpFoundation\Response;

/**
 * The public side of the demo launcher on the login page: the catalog of the demos, the one-click launch, the progress polling and the entry into the
 * ready environment. Anonymous by design (the evaluator has no account); the access token returned by the launch is the credential of the environment.
 */
final class DemoLaunchController extends Controller
{
    use RespondsToSandboxErrors;

    public const string TOKEN_HEADER = 'X-Demo-Access-Token';

    public function __construct(
        private readonly SandboxEnvironmentService $environments,
        private readonly GetSandboxProvisioningStatusHandler $status,
        private readonly SwitchDemoPersonaHandler $personas,
        private readonly LoginResponder $login,
    ) {}

    #[OA\Get(path: '/api/v1/demo/catalog', operationId: 'sandboxDemoCatalog', summary: 'Public catalog of the live demos (CH, IT, holding) with the localized texts of the launcher', tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Blueprints, personas and texts')])]
    public function catalog(Request $request, GetDemoCatalogQuery $query): JsonResponse
    {
        return $this->successResponse($query->handle($this->localeOf($request)));
    }

    #[OA\Post(path: '/api/v1/demo/environments', operationId: 'sandboxDemoLaunch', summary: 'Launch a pre-populated demo environment in one click', tags: ['Sandbox'], responses: [new OA\Response(response: 202, description: 'Environment opened; poll its status')])]
    public function create(LaunchDemoRequest $request): JsonResponse
    {
        return $this->guarded(function () use ($request): JsonResponse {
            $locale = $this->localeOf($request);
            [$environment, $token] = $this->environments->openDemo((string) $request->validated('blueprint_code'), $locale);

            ProvisionDemoEnvironmentJob::dispatch($environment->id);

            $payload = $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $locale));

            return $this->successResponse([...(array) $payload, 'access_token' => $token], __('sandbox_provisioning.messages.launched'), Response::HTTP_ACCEPTED);
        });
    }

    #[OA\Get(path: '/api/v1/demo/environments/{id}', operationId: 'sandboxDemoStatus', summary: 'Provisioning progress of a demo environment (access token header)', tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Status payload')])]
    public function show(Request $request, string $id): JsonResponse
    {
        return $this->guarded(function () use ($request, $id): JsonResponse {
            $environment = $this->authorised($request, $id);

            return $this->successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))));
        });
    }

    #[OA\Post(path: '/api/v1/demo/environments/{id}/session', operationId: 'sandboxDemoSession', summary: 'Enter a ready demo environment as a persona (default CEO)', tags: ['Sandbox'], responses: [new OA\Response(response: 200, description: 'Login payload of the persona plus the sandbox status')])]
    public function session(StartDemoSessionRequest $request, string $id): JsonResponse
    {
        return $this->guarded(function () use ($request, $id): JsonResponse {
            $environment = $this->authorised($request, $id);

            if ($environment->status !== EnvironmentStatus::Ready) {
                throw SandboxException::notReady();
            }

            $persona = (string) ($request->validated('persona') ?? DemoPersona::Ceo->value);
            $resolved = $this->personas->handle(new SwitchDemoPersonaCommand($environment->sandbox_tenant_id, $persona, null, $environment->id));
            $payload = $this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request), activePersona: $persona));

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

    /**
     * @throws SandboxException when the environment does not exist or the access token is wrong
     */
    private function authorised(Request $request, string $id): SandboxEnvironment
    {
        $environment = SandboxEnvironment::query()->find($id);
        $token = (string) $request->header(self::TOKEN_HEADER, '');

        // The same refusal for an unknown environment and for a wrong token: the ids of other evaluators cannot be probed.
        if ($environment === null || ! $environment->environment_type->isPublicDemo() || $token === '' || ! $environment->hasAccessToken($token)) {
            throw SandboxException::invalidAccessToken();
        }

        return $environment;
    }
}
