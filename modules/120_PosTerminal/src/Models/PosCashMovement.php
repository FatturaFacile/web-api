<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Models;

use App\Models\PosSession;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\PosTerminal\Domain\Enums\CashMovementType;

/**
 * Mid-shift cash in, cash out or safe drop of the drawer.
 *
 * @property string $pos_session_id
 * @property string $client_offline_uuid
 * @property string|null $user_id
 * @property CashMovementType $type
 * @property string $amount
 * @property string|null $reason
 * @property string|null $reference
 * @property CarbonInterface|null $occurred_at
 */
final class PosCashMovement extends BaseEnterpriseModel
{
    protected $table = 'pos_cash_movements';

    protected function casts(): array
    {
        return [
            'type' => CashMovementType::class,
            'amount' => 'decimal:2',
            'occurred_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<PosSession, $this> */
    public function session(): BelongsTo
    {
        return $this->belongsTo(PosSession::class, 'pos_session_id');
    }
}
