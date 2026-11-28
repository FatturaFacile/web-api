<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\ChecklistPhase;

/**
 * The 20 point functional checklist of a ticket, once at intake and once after the repair.
 *
 * @property string $ticket_id
 * @property ChecklistPhase $phase
 * @property array<string, string> $results
 * @property int|null $battery_health_percent
 * @property string|null $cosmetic_notes
 * @property bool $bypassed
 * @property string|null $bypass_reason
 * @property Carbon|null $completed_at
 * @property string|null $completed_by
 */
final class DiagnosticChecklist extends BaseEnterpriseModel
{
    protected $table = 'erepair_diagnostic_checklists';

    protected function casts(): array
    {
        return [
            'phase' => ChecklistPhase::class,
            'results' => 'array',
            'battery_health_percent' => 'integer',
            'bypassed' => 'boolean',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<RepairTicket, $this>
     */
    public function ticket(): BelongsTo
    {
        return $this->belongsTo(RepairTicket::class, 'ticket_id');
    }
}
