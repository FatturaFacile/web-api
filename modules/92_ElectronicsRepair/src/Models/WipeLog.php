<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;
use LogicException;
use Modules\ElectronicsRepair\Domain\Enums\WipeEvent;
use Modules\ElectronicsRepair\Domain\Enums\WipeTrigger;

/**
 * Immutable audit trail of the customer credentials (GDPR / Swiss nLPD): every wipe and every reveal of a PIN or pattern. A row can be
 * written once and never changed or deleted. The proof hash binds ticket, moment and what was wiped, never the credential itself.
 *
 * @property string $ticket_id
 * @property WipeEvent $event
 * @property WipeTrigger $trigger
 * @property bool $had_passcode
 * @property bool $had_pattern
 * @property string $proof_hash
 * @property string|null $actor_id
 * @property Carbon $occurred_at
 */
final class WipeLog extends BaseEnterpriseModel
{
    protected $table = 'erepair_gdpr_wipe_logs';

    protected static function booted(): void
    {
        static::updating(static function (): never {
            throw new LogicException('The credential audit trail is immutable.');
        });
        static::deleting(static function (): never {
            throw new LogicException('The credential audit trail is immutable.');
        });
    }

    protected function casts(): array
    {
        return [
            'event' => WipeEvent::class,
            'trigger' => WipeTrigger::class,
            'had_passcode' => 'boolean',
            'had_pattern' => 'boolean',
            'occurred_at' => 'datetime',
        ];
    }
}
