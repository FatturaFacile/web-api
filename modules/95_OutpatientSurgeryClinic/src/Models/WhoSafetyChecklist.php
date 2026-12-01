<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistStatus;

/**
 * One phase of the WHO Surgical Safety Checklist of a procedure with its signed answers.
 *
 * @property string $surgical_procedure_id
 * @property ChecklistPhase $phase
 * @property list<array{key: string, mandatory: bool, checked: bool, note: string|null}> $items
 * @property ChecklistStatus $status
 * @property CarbonInterface|null $completed_at
 * @property string|null $signed_by
 * @property string|null $signature_hash
 */
final class WhoSafetyChecklist extends BaseEnterpriseModel
{
    protected $table = 'who_safety_checklists';

    protected function casts(): array
    {
        return [
            'phase' => ChecklistPhase::class,
            'status' => ChecklistStatus::class,
            'items' => 'array',
            'completed_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }
}
