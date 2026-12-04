<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One status change of a return: who moved it, from which status to which, and the context of the move.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $rma_id
 * @property string|null $from_status
 * @property string $to_status
 * @property string|null $actor_id
 * @property string|null $note
 * @property array<string, mixed>|null $metadata
 */
final class RmaStatusHistoryEntry extends BaseEnterpriseModel
{
    protected $table = 'rma_status_history';

    protected function casts(): array
    {
        return ['metadata' => 'array'];
    }

    /**
     * @return BelongsTo<RmaAuthorization, $this>
     */
    public function rma(): BelongsTo
    {
        return $this->belongsTo(RmaAuthorization::class, 'rma_id');
    }
}
