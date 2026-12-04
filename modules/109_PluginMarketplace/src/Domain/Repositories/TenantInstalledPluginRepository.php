<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Repositories;

use Illuminate\Support\Collection;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * The plugins installed by the active company (the tenant scope keeps every call inside it).
 */
interface TenantInstalledPluginRepository
{
    public function find(string $id): ?TenantInstalledPlugin;

    public function findByPluginId(string $pluginId): ?TenantInstalledPlugin;

    /**
     * @return Collection<int, TenantInstalledPlugin>
     */
    public function all(): Collection;

    /**
     * @return Collection<int, TenantInstalledPlugin>
     */
    public function enabled(): Collection;

    public function save(TenantInstalledPlugin $installed): TenantInstalledPlugin;
}
