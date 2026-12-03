<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;

/**
 * One step of the audit trail of an effect: the transition, the figures, the Prima Nota entry, the bank list and the user. The trail is immutable:
 * a recorded event can neither be changed nor deleted.
 *
 * @property string $portfolio_effect_id
 * @property string $event_type
 * @property string|null $from_status
 * @property string $to_status
 * @property string|null $amount
 * @property array<string, mixed>|null $financials
 * @property string|null $prima_nota_id
 * @property string|null $bill_discount_list_id
 * @property string|null $protest_dossier_id
 * @property string|null $user_id
 * @property CarbonInterface $occurred_at
 * @property string|null $notes
 */
final class EffectLifecycleEvent extends BaseEnterpriseModel
{
    protected $table = 'effect_lifecycle_events';

    protected static function booted(): void
    {
        self::updating(static function (): never {
            throw PortfolioException::because('lifecycle_event_immutable');
        });
        self::deleting(static function (): never {
            throw PortfolioException::because('lifecycle_event_immutable');
        });
    }

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'financials' => 'array', 'occurred_at' => 'datetime'];
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function effect(): BelongsTo
    {
        return $this->belongsTo(PortfolioEffect::class, 'portfolio_effect_id');
    }
}
