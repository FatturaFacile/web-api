<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Tenant configuration of one data quality rule of an entity. A rule without a row is enabled with the catalog defaults.
 *
 * @property string $entity_type
 * @property string $rule_type
 * @property string $rule_code
 * @property bool $is_enabled
 * @property string $severity
 * @property array<string, mixed>|null $config
 */
final class BulkDataQualityRule extends BaseEnterpriseModel
{
    protected $table = 'bulk_data_quality_rules';

    protected function casts(): array
    {
        return ['is_enabled' => 'boolean', 'config' => 'array'];
    }
}
