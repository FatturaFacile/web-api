<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One entry of the status timeline of an invoice (transmission, API refresh, webhook, manual action).
 *
 * @property string $invoice_id
 * @property string $source api | webhook | sync | local
 * @property string|null $state
 * @property string|null $external_status
 * @property string|null $message
 * @property array<string, mixed>|null $payload
 * @property Carbon $occurred_at
 */
final class OaiInvoiceEvent extends BaseEnterpriseModel
{
    protected $table = 'oai_invoice_events';

    protected function casts(): array
    {
        return ['payload' => 'array', 'occurred_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<OaiInvoice, $this>
     */
    public function invoice(): BelongsTo
    {
        return $this->belongsTo(OaiInvoice::class, 'invoice_id');
    }
}
