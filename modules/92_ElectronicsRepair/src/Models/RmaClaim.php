<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\ElectronicsRepair\Domain\Enums\RmaStatus;

/**
 * A defective spare part returned to its supplier, with the RMA tracking status and the credit note that closes it.
 *
 * @property string $ticket_part_id
 * @property string $rma_number
 * @property string $supplier_name
 * @property RmaStatus $status
 * @property string|null $reason
 * @property string|null $tracking_code
 * @property string|null $credit_note_reference
 * @property string|null $credit_amount
 * @property Carbon|null $shipped_at
 * @property Carbon|null $resolved_at
 */
final class RmaClaim extends BaseEnterpriseModel
{
    protected $table = 'erepair_supplier_rma_claims';

    protected function casts(): array
    {
        return [
            'status' => RmaStatus::class,
            'credit_amount' => 'decimal:2',
            'shipped_at' => 'datetime',
            'resolved_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<TicketPart, $this>
     */
    public function part(): BelongsTo
    {
        return $this->belongsTo(TicketPart::class, 'ticket_part_id');
    }
}
