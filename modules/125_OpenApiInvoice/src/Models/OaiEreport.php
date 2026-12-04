<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A French e-reporting submission (FR-ereporting) or a payment notification (FR-payment-notifications).
 *
 * @property string $kind report | payment_received | payment_notification
 * @property string|null $remote_id
 * @property string|null $fiscal_id
 * @property string|null $type_code IN | RE
 * @property string|null $document_id
 * @property string|null $state
 * @property array<string, mixed>|null $request_payload
 * @property array<string, mixed>|null $payload
 * @property string|null $error_code
 * @property string|null $error_message
 * @property Carbon|null $last_synced_at
 */
final class OaiEreport extends BaseEnterpriseModel
{
    protected $table = 'oai_ereports';

    protected function casts(): array
    {
        return ['request_payload' => 'array', 'payload' => 'array', 'last_synced_at' => 'datetime'];
    }
}
