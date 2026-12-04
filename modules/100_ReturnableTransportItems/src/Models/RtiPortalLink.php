<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\ReturnableTransportItems\Domain\Enums\CounterpartyType;

/**
 * Mod 234 (issue #480), table rti_portal_links.
 *
 * @property CounterpartyType $counterparty_type
 * @property string $counterparty_id
 * @property string $token_hash
 * @property CarbonInterface $expires_at
 * @property CarbonInterface|null $last_used_at
 */
final class RtiPortalLink extends BaseEnterpriseModel
{
    protected $table = 'rti_portal_links';

    protected function casts(): array
    {
        return [
            'counterparty_type' => CounterpartyType::class,
            'expires_at' => 'datetime',
            'last_used_at' => 'datetime',
        ];
    }
}
