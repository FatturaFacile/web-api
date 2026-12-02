<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * An action of an 8D report (containment D3, corrective D5, validation D6, preventive D7). Corrective and preventive actions are mirrored by a real CAPA action of the quality module.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $eight_d_id
 * @property int $discipline
 * @property string $type
 * @property string $title
 * @property string|null $description
 * @property string|null $assignee_id
 * @property Carbon|null $target_date
 * @property Carbon|null $completed_at
 * @property string|null $evidence_document_id
 * @property string|null $evidence_notes
 * @property string $status
 * @property string|null $capa_action_id
 * @property string|null $created_by
 */
final class EightDAction extends BaseEnterpriseModel
{
    public const array Types = ['corrective', 'preventive', 'containment'];

    public const array Statuses = ['open', 'in_progress', 'done', 'cancelled'];

    public const array Disciplines = [3, 5, 6, 7];

    protected $table = 'qmc_eight_d_actions';

    protected function casts(): array
    {
        return [
            'discipline' => 'integer',
            'target_date' => 'date',
            'completed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<EightDReport, $this>
     */
    public function report(): BelongsTo
    {
        return $this->belongsTo(EightDReport::class, 'eight_d_id');
    }
}
