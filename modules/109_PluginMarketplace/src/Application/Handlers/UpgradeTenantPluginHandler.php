<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\PluginMarketplace\Application\Commands\UpgradeTenantPluginCommand;
use Modules\PluginMarketplace\Application\Services\PluginCircuitBreaker;
use Modules\PluginMarketplace\Application\Services\PluginLocalizationRegistrar;
use Modules\PluginMarketplace\Application\Services\PluginMigrationRunner;
use Modules\PluginMarketplace\Application\Services\PluginPackageGuard;
use Modules\PluginMarketplace\Application\Services\PluginSettingsService;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\Services\SemVerCompatibilityChecker;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * UpgradeTenantPluginCommand: verifies the signature and compatibility of the catalog version, checks the upgrade path (forward only, a new major version
 * needs the acceptance of the breaking change) and the new consent, runs only the newer migrations, refreshes the localization bundle and keeps the encrypted
 * settings (new values are merged over them; the new schema must accept the result). The circuit breaker starts again closed.
 */
final class UpgradeTenantPluginHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginPackageGuard $guard,
        private readonly SemVerCompatibilityChecker $compatibility,
        private readonly PluginSettingsService $settings,
        private readonly PluginMigrationRunner $migrations,
        private readonly PluginLocalizationRegistrar $localization,
        private readonly PluginCircuitBreaker $breaker,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(UpgradeTenantPluginCommand $command): TenantInstalledPlugin
    {
        $installed = $this->installed->find($command->installedId)
            ?? throw PluginDomainException::because('not_installed', [], 404);
        $manifest = $this->catalog->findByPluginId($installed->plugin_id)
            ?? throw PluginDomainException::because('plugin_not_found', ['plugin_id' => $installed->plugin_id], 404);

        $data = $this->guard->assertInstallable($manifest);
        $this->compatibility->assertUpgradePath($installed->installed_version, $manifest->version, $command->acceptBreaking);
        $this->guard->assertConsent($data, $command->acceptedPermissions, $command->acceptedDomains);

        $stored = $installed->encrypted_settings_json ?? [];
        $settings = $this->settings->prepare($manifest, array_merge($stored, $command->settings), $stored);
        $tenantId = (string) $this->tenantContext->getTenantId();
        $fromVersion = $installed->installed_version;

        return DB::transaction(function () use ($installed, $manifest, $data, $settings, $tenantId, $fromVersion): TenantInstalledPlugin {
            $this->migrations->apply($manifest, $fromVersion);
            $this->localization->register($tenantId, $manifest);

            $installed->installed_version = $manifest->version;
            $installed->encrypted_settings_json = $settings;
            $installed->granted_permissions = $data->permissionValues();
            $this->installed->save($installed);
            $this->breaker->reset($installed);

            return $installed;
        });
    }
}
