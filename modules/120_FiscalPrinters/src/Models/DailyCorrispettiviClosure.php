<?php

declare(strict_types=1);

namespace Modules\FiscalPrinters\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\FiscalPrinters\Domain\Enums\ClosureTransmissionStatus;

/**
 * The daily Z closure of a fiscal device: the totals the device froze, their VAT split, the transmission to the Agenzia delle Entrate and the
 * links to the corrispettivi register (`daily_corrispettivi`) and the ledger journal entry (Prima Nota) it was posted to.
 *
 * @property string $fiscal_device_id
 * @property CarbonInterface $closure_date
 * @property int $z_report_number
 * @property int $receipts_count
 * @property int $voids_count
 * @property int $returns_count
 * @property string $total_cash
 * @property string $total_electronic_payment
 * @property string $total_amount
 * @property list<array<string, mixed>>|null $total_vat_breakdown_json
 * @property string|null $raw_z_xml_payload
 * @property string|null $ade_transmission_id
 * @property ClosureTransmissionStatus $transmission_status
 * @property string|null $rejection_reason
 * @property string|null $corrispettivi_register_entry_id
 * @property string|null $journal_entry_id
 * @property string|null $closed_by_user_id
 * @property CarbonInterface|null $closed_at
 */
final class DailyCorrispettiviClosure extends BaseEnterpriseModel
{
    protected $table = 'daily_corrispettivi_closures';

    protected function casts(): array
    {
        return [
            'closure_date' => 'date',
            'z_report_number' => 'integer',
            'receipts_count' => 'integer',
            'voids_count' => 'integer',
            'returns_count' => 'integer',
            'total_cash' => 'decimal:2',
            'total_electronic_payment' => 'decimal:2',
            'total_amount' => 'decimal:2',
            'total_vat_breakdown_json' => 'array',
            'transmission_status' => ClosureTransmissionStatus::class,
            'closed_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<FiscalPrinterDevice, $this>
     */
    public function device(): BelongsTo
    {
        return $this->belongsTo(FiscalPrinterDevice::class, 'fiscal_device_id');
    }
}
