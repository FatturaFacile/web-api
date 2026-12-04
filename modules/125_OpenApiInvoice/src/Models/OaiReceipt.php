<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * An Italian electronic receipt (IT-receipts) or e-receipt (IT-e-receipts), a sale, a return or a void.
 *
 * @property string $kind receipt | e_receipt
 * @property string|null $remote_id
 * @property string|null $fiscal_id
 * @property string $type sale | return | void
 * @property string $status
 * @property string|null $document_number
 * @property Carbon|null $document_date
 * @property string|null $total_amount
 * @property string|null $parent_receipt_id
 * @property string|null $store_id
 * @property string|null $cr_id
 * @property string|null $cashier_id
 * @property bool $is_voidable
 * @property bool $is_returnable
 * @property list<array<string, mixed>>|null $items
 * @property array<string, mixed>|null $request_payload
 * @property array<string, mixed>|null $payload
 * @property string|null $error_code
 * @property string|null $error_message
 * @property Carbon|null $queued_window_notice_at
 * @property Carbon|null $last_synced_at
 */
final class OaiReceipt extends BaseEnterpriseModel
{
    protected $table = 'oai_receipts';

    protected function casts(): array
    {
        return [
            'document_date' => 'datetime',
            'total_amount' => 'decimal:2',
            'is_voidable' => 'boolean',
            'is_returnable' => 'boolean',
            'items' => 'array',
            'request_payload' => 'array',
            'payload' => 'array',
            'queued_window_notice_at' => 'datetime',
            'last_synced_at' => 'datetime',
        ];
    }
}
