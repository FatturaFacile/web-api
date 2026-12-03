<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Modules\PluginMarketplace\Application\Commands\ConfigurePluginSettingsCommand;
use Modules\PluginMarketplace\Application\Services\PluginSettingsService;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * ConfigurePluginSettingsCommand: validates the payload against config_schema_json and stores it encrypted at rest; a secret sent back as the mask keeps its value.
 */
final class ConfigurePluginSettingsHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginSettingsService $settings,
    ) {}

    /**
     * @throws PluginDomainException
     */
    public function handle(ConfigurePluginSettingsCommand $command): TenantInstalledPlugin
    {
        $installed = $this->installed->find($command->installedId)
            ?? throw PluginDomainException::because('not_installed', [], 404);
        $manifest = $this->catalog->findByPluginId($installed->plugin_id)
            ?? throw PluginDomainException::because('plugin_not_found', ['plugin_id' => $installed->plugin_id], 404);

        $installed->encrypted_settings_json = $this->settings->prepare($manifest, $command->settings, $installed->encrypted_settings_json ?? []);

        return $this->installed->save($installed);
    }
}
