<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Handlers;

use Illuminate\Support\Collection;
use Modules\PluginMarketplace\Application\Queries\GetTenantInstalledPluginsQuery;
use Modules\PluginMarketplace\Application\Queries\InstalledPluginView;
use Modules\PluginMarketplace\Application\Services\PluginSettingsService;
use Modules\PluginMarketplace\Domain\Exceptions\PluginDomainException;
use Modules\PluginMarketplace\Domain\Repositories\MarketplaceCatalogRepository;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\ValueObjects\SemVer;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * GetTenantInstalledPluginsQuery: the installed plugins of the active company (or one of them) with health and masked settings.
 */
final class GetTenantInstalledPluginsHandler
{
    public function __construct(
        private readonly MarketplaceCatalogRepository $catalog,
        private readonly TenantInstalledPluginRepository $installed,
        private readonly PluginSettingsService $settings,
    ) {}

    /**
     * @return Collection<int, InstalledPluginView>
     *
     * @throws PluginDomainException not_installed when a requested id is not found
     */
    public function handle(GetTenantInstalledPluginsQuery $query): Collection
    {
        if ($query->installedId !== null) {
            $row = $this->installed->find($query->installedId) ?? throw PluginDomainException::because('not_installed', [], 404);
            $rows = new Collection([$row]);
        } else {
            $rows = $this->installed->all();
        }

        return $rows->map(function (TenantInstalledPlugin $row): InstalledPluginView {
            $manifest = $this->catalog->findByPluginId($row->plugin_id);

            return new InstalledPluginView(
                $row,
                $manifest,
                $manifest === null ? [] : $this->settings->masked($manifest, $row->encrypted_settings_json),
                $manifest !== null && SemVer::parse($manifest->version)->isGreaterThan(SemVer::parse($row->installed_version)),
            );
        })->values();
    }
}
