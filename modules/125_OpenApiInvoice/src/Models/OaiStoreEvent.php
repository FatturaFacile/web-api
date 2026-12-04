<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * An audited action on a store (IT-store-events): close, emergency report, offline or inactivity communication.
 *
 * @property string|null $remote_id
 * @property string|null $fiscal_id
 * @property string $store_id
 * @property string|null $pem_serial
 * @property string $action
 * @property array<string, mixed>|null $request_data
 * @property array<string, mixed>|null $response
 * @property Carbon|null $occurred_at
 */
final class OaiStoreEvent extends BaseEnterpriseModel
{
    protected $table = 'oai_store_events';

    protected function casts(): array
    {
        return ['request_data' => 'array', 'response' => 'array', 'occurred_at' => 'datetime'];
    }
}
