<?php

declare(strict_types=1);

namespace Modules\Quality\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One entry of the activity timeline of a non-conformity (status change, evidence, analysis, action...). The
 * immutable audit ledger stays the legal record; this table feeds the workspace timeline.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $nonconformity_id
 * @property int $seq
 * @property string $event
 * @property string|null $from_status
 * @property string|null $to_status
 * @property string|null $actor_id
 * @property array<string, mixed>|null $payload
 */
final class QmsNonconformityEvent extends BaseEnterpriseModel
{
    protected $table = 'qms_nonconformity_events';

    protected function casts(): array
    {
        return ['payload' => 'array'];
    }

    /**
     * @return BelongsTo<QmsNonconformity, $this>
     */
    public function nonconformity(): BelongsTo
    {
        return $this->belongsTo(QmsNonconformity::class, 'nonconformity_id');
    }
}
