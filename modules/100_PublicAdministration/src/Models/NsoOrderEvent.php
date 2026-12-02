<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * The history of an NSO order: reception, match, responses, changes of status, the sales order and the invoice generated from it.
 *
 * @property string $nso_order_id
 * @property string $type
 * @property string|null $from_status
 * @property string|null $to_status
 * @property string|null $user_id
 * @property array<string, mixed>|null $payload
 */
final class NsoOrderEvent extends BaseEnterpriseModel
{
    protected $table = 'nso_order_events';

    protected function casts(): array
    {
        return ['payload' => 'array'];
    }
}
