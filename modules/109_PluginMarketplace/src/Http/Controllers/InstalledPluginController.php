<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use Illuminate\Support\Facades\Gate;
use Modules\PluginMarketplace\Application\Commands\ConfigurePluginSettingsCommand;
use Modules\PluginMarketplace\Application\Commands\EnableOrDisableTenantPluginCommand;
use Modules\PluginMarketplace\Application\Commands\InstallTenantPluginCommand;
use Modules\PluginMarketplace\Application\Commands\ResetPluginCircuitBreakerCommand;
use Modules\PluginMarketplace\Application\Commands\UpgradeTenantPluginCommand;
use Modules\PluginMarketplace\Application\Handlers\ConfigurePluginSettingsHandler;
use Modules\PluginMarketplace\Application\Handlers\EnableOrDisableTenantPluginHandler;
use Modules\PluginMarketplace\Application\Handlers\GetTenantInstalledPluginsHandler;
use Modules\PluginMarketplace\Application\Handlers\InstallTenantPluginHandler;
use Modules\PluginMarketplace\Application\Handlers\ResetPluginCircuitBreakerHandler;
use Modules\PluginMarketplace\Application\Handlers\UpgradeTenantPluginHandler;
use Modules\PluginMarketplace\Application\Queries\GetTenantInstalledPluginsQuery;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Http\Controllers\Concerns\InteractsWithPlugins;
use Modules\PluginMarketplace\Http\Requests\ConfigurePluginSettingsRequest;
use Modules\PluginMarketplace\Http\Requests\InstallPluginRequest;
use Modules\PluginMarketplace\Http\Requests\SetPluginStatusRequest;
use Modules\PluginMarketplace\Http\Requests\UpgradePluginRequest;
use Modules\PluginMarketplace\Http\Resources\InstalledPluginResource;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;
use OpenApi\Attributes as OA;

/**
 * The plugins installed by the active company: install, upgrade, configure, enable or disable and reset the circuit breaker. Each action is a command of the
 * application layer; the controller only authorizes, translates the request and shapes the answer.
 */
final class InstalledPluginController extends Controller
{
    use ApiResponse;
    use InteractsWithPlugins;

    private const array SECURITY = [['bearerAuth' => [], 'tenantHeader' => []]];

    #[OA\Get(path: '/api/v1/plugins/installed', operationId: 'pluginsInstalledIndex', summary: 'Installed plugins with health and masked settings', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Installed plugins')])]
    public function index(GetTenantInstalledPluginsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TenantInstalledPlugin::class);

        return $this->successResponse(InstalledPluginResource::collection($handler->handle(new GetTenantInstalledPluginsQuery)), $this->message('listed'));
    }

    #[OA\Get(path: '/api/v1/plugins/installed/{id}', operationId: 'pluginsInstalledShow', summary: 'One installed plugin', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Installed plugin')])]
    public function show(string $id, GetTenantInstalledPluginsHandler $handler): JsonResponse
    {
        Gate::authorize('viewAny', TenantInstalledPlugin::class);
        $view = $handler->handle(new GetTenantInstalledPluginsQuery($id))->first();

        return $this->successResponse(new InstalledPluginResource($view), $this->message('loaded'));
    }

    #[OA\Post(path: '/api/v1/plugins/installed', operationId: 'pluginsInstalledStore', summary: 'Install a plugin after verifying its signature and the consent to its permissions and outbound hosts', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 201, description: 'Installed plugin')])]
    public function store(InstallPluginRequest $request, InstallTenantPluginHandler $install, GetTenantInstalledPluginsHandler $query): JsonResponse
    {
        Gate::authorize('create', TenantInstalledPlugin::class);

        $installed = $install->handle(new InstallTenantPluginCommand(
            pluginId: (string) $request->input('plugin_id'),
            userId: $this->userId(),
            acceptedPermissions: array_values(array_map('strval', (array) $request->input('accepted_permissions', []))),
            acceptedDomains: array_values(array_map('strval', (array) $request->input('accepted_domains', []))),
            settings: (array) $request->input('settings', []),
        ));

        return $this->createdResponse($this->resource($query, (string) $installed->id), $this->message('installed'));
    }

    #[OA\Post(path: '/api/v1/plugins/installed/{id}/upgrade', operationId: 'pluginsInstalledUpgrade', summary: 'Upgrade an installed plugin to the catalog version', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Upgraded plugin')])]
    public function upgrade(string $id, UpgradePluginRequest $request, UpgradeTenantPluginHandler $upgrade, GetTenantInstalledPluginsHandler $query): JsonResponse
    {
        $this->authorizeRecord('update', $id);

        $upgrade->handle(new UpgradeTenantPluginCommand(
            installedId: $id,
            acceptedPermissions: array_values(array_map('strval', (array) $request->input('accepted_permissions', []))),
            acceptedDomains: array_values(array_map('strval', (array) $request->input('accepted_domains', []))),
            acceptBreaking: $request->boolean('accept_breaking'),
            settings: (array) $request->input('settings', []),
        ));

        return $this->successResponse($this->resource($query, $id), $this->message('upgraded'));
    }

    #[OA\Put(path: '/api/v1/plugins/installed/{id}/settings', operationId: 'pluginsInstalledSettings', summary: 'Replace the settings of an installed plugin (validated by its JSON schema, encrypted at rest)', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Configured plugin')])]
    public function configure(string $id, ConfigurePluginSettingsRequest $request, ConfigurePluginSettingsHandler $configure, GetTenantInstalledPluginsHandler $query): JsonResponse
    {
        $this->authorizeRecord('update', $id);
        $configure->handle(new ConfigurePluginSettingsCommand($id, (array) $request->input('settings', [])));

        return $this->successResponse($this->resource($query, $id), $this->message('configured'));
    }

    #[OA\Patch(path: '/api/v1/plugins/installed/{id}/status', operationId: 'pluginsInstalledStatus', summary: 'Enable or disable an installed plugin', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Plugin')])]
    public function status(string $id, SetPluginStatusRequest $request, EnableOrDisableTenantPluginHandler $toggle, GetTenantInstalledPluginsHandler $query): JsonResponse
    {
        $this->authorizeRecord('update', $id);
        $enabled = $request->boolean('enabled');
        $toggle->handle(new EnableOrDisableTenantPluginCommand($id, $enabled));

        return $this->successResponse($this->resource($query, $id), $this->message($enabled ? 'enabled' : 'disabled'));
    }

    #[OA\Post(path: '/api/v1/plugins/installed/{id}/circuit-breaker/reset', operationId: 'pluginsInstalledCircuitReset', summary: 'Reset a tripped circuit breaker', security: self::SECURITY, tags: ['Plugins'], responses: [new OA\Response(response: 200, description: 'Plugin')])]
    public function resetCircuitBreaker(string $id, ResetPluginCircuitBreakerHandler $reset, GetTenantInstalledPluginsHandler $query): JsonResponse
    {
        $this->authorizeRecord('update', $id);
        $reset->handle(new ResetPluginCircuitBreakerCommand($id));

        return $this->successResponse($this->resource($query, $id), $this->message('circuit_reset'));
    }

    private function authorizeRecord(string $ability, string $id): void
    {
        $record = app(TenantInstalledPluginRepository::class)->find($id);

        if ($record === null) {
            Gate::authorize('viewAny', TenantInstalledPlugin::class);

            return;
        }

        Gate::authorize($ability, $record);
    }

    private function resource(GetTenantInstalledPluginsHandler $query, string $id): InstalledPluginResource
    {
        return new InstalledPluginResource($query->handle(new GetTenantInstalledPluginsQuery($id))->firstOrFail());
    }
}
