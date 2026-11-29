<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\EquineVertical\Domain\Enums\SubstanceCategory;

/**
 * Antidoping / withdrawal catalogue entry (FEI detection time, clinical withdrawal, DPA ban, essential substance flag). Rows without a company are the shared reference catalogue.
 *
 * @property string $code
 * @property SubstanceCategory $category
 * @property int $detection_time_hours
 * @property int|null $ia_detection_time_hours
 * @property int $withdrawal_time_hours
 * @property int $meat_withdrawal_days
 * @property bool $banned_for_dpa
 * @property bool $essential_substance
 */
final class Substance extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'equine_substances';

    protected function casts(): array
    {
        return [
            'category' => SubstanceCategory::class,
            'detection_time_hours' => 'integer',
            'ia_detection_time_hours' => 'integer',
            'withdrawal_time_hours' => 'integer',
            'meat_withdrawal_days' => 'integer',
            'banned_for_dpa' => 'boolean',
            'essential_substance' => 'boolean',
        ];
    }
}
