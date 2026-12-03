<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\SoftwareMspOperations\Domain\Enums\LedgerKind;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;

/**
 * Entry of the immutable hours ledger of a contract: the time worked on a ticket and how it became deducted hours, or an adjustment, top-up or reversal. Never updated or deleted.
 *
 * @property LedgerKind $kind
 * @property Carbon $worked_at
 * @property int $raw_minutes
 * @property bool $grace_applied
 * @property int $rounded_minutes
 * @property TimeBand|null $time_band
 * @property TicketPriority|null $priority
 * @property string $multiplier
 * @property string $deducted_hours
 * @property string $credited_hours
 * @property string $balance_after
 */
final class TicketTimeDeduction extends BaseEnterpriseModel
{
    protected $table = 'ticket_time_deductions';

    protected function casts(): array
    {
        return [
            'kind' => LedgerKind::class,
            'worked_at' => 'datetime',
            'raw_minutes' => 'integer',
            'grace_applied' => 'boolean',
            'rounded_minutes' => 'integer',
            'time_band' => TimeBand::class,
            'priority' => TicketPriority::class,
            'multiplier' => 'decimal:2',
            'deducted_hours' => 'decimal:4',
            'credited_hours' => 'decimal:4',
            'balance_after' => 'decimal:4',
        ];
    }

    /**
     * @return BelongsTo<MspContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(MspContract::class, 'msp_contract_id');
    }

    /**
     * @return BelongsTo<TicketTimeDeduction, $this>
     */
    public function reverses(): BelongsTo
    {
        return $this->belongsTo(TicketTimeDeduction::class, 'reverses_id');
    }

    protected static function booted(): void
    {
        $refuse = static function (): never {
            throw MspException::because('ledger_immutable', [], 409);
        };

        self::updating($refuse);
        self::deleting($refuse);
    }
}
