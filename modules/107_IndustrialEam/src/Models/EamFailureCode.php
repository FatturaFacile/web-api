<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\IndustrialEam\Domain\Enums\FailureCodeLevel;

/**
 * ISO 14224 taxonomy entry. Rows without a tenant are the global catalog (read-only); the label is the text EAM.FC.<code> of the translation store.
 *
 * @property string $code
 * @property FailureCodeLevel $level
 * @property string|null $parent_code
 * @property int $sort_order
 * @property bool $is_active
 */
final class EamFailureCode extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'ieam_failure_codes';

    protected function casts(): array
    {
        return ['level' => FailureCodeLevel::class, 'sort_order' => 'integer', 'is_active' => 'boolean'];
    }
}
