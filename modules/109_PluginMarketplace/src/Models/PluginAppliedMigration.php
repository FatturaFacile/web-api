<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * A declarative plugin migration already applied for a company.
 *
 * @property string $plugin_id
 * @property string $migration_key
 * @property string $plugin_version
 * @property CarbonInterface $applied_at
 */
final class PluginAppliedMigration extends BaseEnterpriseModel
{
    protected $table = 'plugin_applied_migrations';

    protected function casts(): array
    {
        return ['applied_at' => 'datetime'];
    }
}
