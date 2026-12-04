<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;

/**
 * Item of the WHO checklist template (global rows have no company).
 *
 * @property ChecklistPhase $phase
 * @property string $item_key
 * @property bool $is_mandatory
 * @property int $sort_order
 */
final class WhoChecklistTemplateItem extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'who_checklist_template_items';

    protected function casts(): array
    {
        return [
            'phase' => ChecklistPhase::class,
            'is_mandatory' => 'boolean',
            'sort_order' => 'integer',
        ];
    }
}
