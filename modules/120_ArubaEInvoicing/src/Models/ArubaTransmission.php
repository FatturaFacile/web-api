<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;

/**
 * Ledger of the invoices exchanged through Aruba: sent (out) and received (in).
 *
 * @property string $direction out|in
 * @property string|null $aruba_id
 * @property string $filename
 * @property string|null $sdi_id
 * @property int|null $status_code
 * @property string $status
 * @property string|null $status_description
 * @property string|null $doc_type
 * @property string|null $invoice_type
 * @property string|null $sender_description
 * @property string|null $sender_vat_code
 * @property string|null $sender_fiscal_code
 * @property string|null $receiver_description
 * @property string|null $receiver_vat_code
 * @property string|null $receiver_fiscal_code
 * @property string|null $invoice_number
 * @property CarbonInterface|null $invoice_date
 * @property string|null $total_document
 * @property bool $signed
 * @property bool $pdd_available
 * @property string $source
 * @property string|null $sync_error_code
 * @property string|null $sync_error_description
 * @property list<array<string, mixed>>|null $async_errors
 * @property string|null $invoice_id
 * @property string|null $passive_invoice_id
 * @property string|null $xml_path
 * @property string|null $zip_path
 * @property string|null $pdd_path
 * @property CarbonInterface|null $aruba_created_at
 * @property CarbonInterface|null $aruba_updated_at
 * @property CarbonInterface|null $imported_at
 * @property CarbonInterface|null $last_synced_at
 * @property array<string, mixed>|null $payload
 */
final class ArubaTransmission extends BaseEnterpriseModel
{
    public const string Out = 'out';

    public const string In = 'in';

    protected $table = 'aruba_transmissions';

    protected function casts(): array
    {
        return [
            'invoice_date' => 'date',
            'total_document' => 'decimal:2',
            'signed' => 'boolean',
            'pdd_available' => 'boolean',
            'async_errors' => 'array',
            'payload' => 'array',
            'aruba_created_at' => 'datetime',
            'aruba_updated_at' => 'datetime',
            'imported_at' => 'datetime',
            'last_synced_at' => 'datetime',
            'status_code' => 'integer',
        ];
    }

    public function statusEnum(): ArubaInvoiceStatus
    {
        return ArubaInvoiceStatus::tryFrom($this->status) ?? ArubaInvoiceStatus::Processing;
    }

    /** @return HasMany<ArubaNotification, $this> */
    public function notifications(): HasMany
    {
        return $this->hasMany(ArubaNotification::class, 'aruba_transmission_id');
    }

    /** @return HasMany<ArubaEsitoCommittente, $this> */
    public function esiti(): HasMany
    {
        return $this->hasMany(ArubaEsitoCommittente::class, 'aruba_transmission_id');
    }
}
