<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Infrastructure\Persistence;

use Illuminate\Support\Collection;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

final class EloquentTenantInstalledPluginRepository implements TenantInstalledPluginRepository
{
    public function find(string $id): ?TenantInstalledPlugin
    {
        return TenantInstalledPlugin::query()->whereKey($id)->first();
    }

    public function findByPluginId(string $pluginId): ?TenantInstalledPlugin
    {
        return TenantInstalledPlugin::query()->where('plugin_id', $pluginId)->first();
    }

    public function all(): Collection
    {
        return TenantInstalledPlugin::query()->orderBy('plugin_id')->get();
    }

    public function enabled(): Collection
    {
        return TenantInstalledPlugin::query()->where('is_enabled', true)->orderBy('plugin_id')->get();
    }

    public function save(TenantInstalledPlugin $installed): TenantInstalledPlugin
    {
        $installed->save();

        return $installed;
    }
}
