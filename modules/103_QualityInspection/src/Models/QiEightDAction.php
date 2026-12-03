<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A containment (D3), corrective (D5) or preventive (D7) task of an 8D investigation.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $eight_d_id
 * @property string $kind
 * @property string $description
 * @property string|null $assignee_id
 * @property Carbon|null $due_date
 * @property string $status
 * @property Carbon|null $completed_at
 */
final class QiEightDAction extends BaseEnterpriseModel
{
    protected $table = 'qi_eight_d_actions';

    protected function casts(): array
    {
        return ['due_date' => 'date', 'completed_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<QiEightD, $this>
     */
    public function investigation(): BelongsTo
    {
        return $this->belongsTo(QiEightD::class, 'eight_d_id');
    }
}
