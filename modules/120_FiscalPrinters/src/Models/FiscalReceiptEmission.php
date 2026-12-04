<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Models;

use App\Models\PosSale;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\FiscalPrinters\Domain\Enums\EmissionTransmissionStatus;
use Modules\FiscalPrinters\Domain\Enums\ReceiptDocumentType;

/**
 * A fiscal receipt (or its void / return) handed to a fiscal device. `cash_amount` is what the till takes in cash (rounded to 5 Rappen in
 * Switzerland), `electronic_amount` what the card or TWINT paid; the rounding delta is recorded explicitly.
 *
 * @property string|null $pos_order_id
 * @property string $fiscal_device_id
 * @property ReceiptDocumentType $document_type
 * @property int|null $z_closure_number
 * @property int|null $receipt_progressive_number
 * @property string|null $lottery_code
 * @property string|null $customer_tax_id_for_invoice
 * @property string|null $original_emission_id
 * @property string|null $original_matricola_rt
 * @property CarbonInterface|null $original_emission_date
 * @property int|null $original_z_closure_number
 * @property int|null $original_receipt_number
 * @property string $cash_amount
 * @property string $electronic_amount
 * @property string $cash_rounding_delta
 * @property string $total_amount
 * @property list<array<string, mixed>>|null $vat_breakdown_json
 * @property list<array<string, mixed>>|null $lines_json
 * @property string|null $void_reason
 * @property string|null $issued_by_user_id
 * @property string|null $raw_request_payload
 * @property string|null $raw_device_response
 * @property EmissionTransmissionStatus $transmission_status
 * @property CarbonInterface|null $emitted_at
 */
final class FiscalReceiptEmission extends BaseEnterpriseModel
{
    protected $table = 'fiscal_receipt_emissions';

    protected function casts(): array
    {
        return [
            'document_type' => ReceiptDocumentType::class,
            'transmission_status' => EmissionTransmissionStatus::class,
            'z_closure_number' => 'integer',
            'receipt_progressive_number' => 'integer',
            'original_z_closure_number' => 'integer',
            'original_receipt_number' => 'integer',
            'original_emission_date' => 'date',
            'cash_amount' => 'decimal:2',
            'electronic_amount' => 'decimal:2',
            'cash_rounding_delta' => 'decimal:2',
            'total_amount' => 'decimal:2',
            'vat_breakdown_json' => 'array',
            'lines_json' => 'array',
            'emitted_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FiscalPrinterDevice, $this>
     */
    public function device(): BelongsTo
    {
        return $this->belongsTo(FiscalPrinterDevice::class, 'fiscal_device_id');
    }

    /**
     * @return BelongsTo<PosSale, $this>
     */
    public function posOrder(): BelongsTo
    {
        return $this->belongsTo(PosSale::class, 'pos_order_id');
    }

    /**
     * The voids and returns issued against this receipt.
     *
     * @return HasMany<self, $this>
     */
    public function reversals(): HasMany
    {
        return $this->hasMany(self::class, 'original_emission_id');
    }

    /**
     * @return BelongsTo<self, $this>
     */
    public function original(): BelongsTo
    {
        return $this->belongsTo(self::class, 'original_emission_id');
    }
}
