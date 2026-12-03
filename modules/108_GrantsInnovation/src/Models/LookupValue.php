<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;

/**
 * Reference value of the module (Innosuisse hourly caps, F24 tax codes, academic partners, statutory clause templates); null tenant = global.
 *
 * @property string $kind
 * @property string $code
 * @property string|null $jurisdiction
 * @property string|null $numeric_value
 * @property string|null $currency
 * @property string $label_key
 * @property string|null $text_value
 * @property int $sort_order
 * @property bool $is_active
 */
final class LookupValue extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'grants_lookup_values';

    protected function casts(): array
    {
        return [
            'numeric_value' => 'decimal:4',
            'is_active' => 'boolean',
        ];
    }
}
