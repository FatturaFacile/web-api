<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Models;

use App\Casts\EncryptedField;
use App\Models\Concerns\HasEncryptedFields;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Traceability record of an implanted device: UDI, lot, serial, expiry and the patient.
 *
 * @property string $surgical_procedure_id
 * @property string|null $implant_stock_lot_id
 * @property string $udi_barcode
 * @property string $gtin
 * @property string|null $lot_number
 * @property string|null $serial_number
 * @property CarbonInterface|null $expiry_date
 * @property string $device_name
 * @property string $manufacturer
 * @property int $quantity
 * @property string $patient_name
 * @property CarbonInterface $implanted_at
 * @property bool $is_consignment
 * @property string $unit_cost
 */
final class ImplantableProsthesisLog extends BaseEnterpriseModel
{
    use HasEncryptedFields;

    protected $table = 'implantable_prosthesis_logs';

    /** @var array<string, string|null> AES-256-GCM encrypted fields (no blind index) */
    protected array $encryptedFields = ['patient_name' => null];

    /** @var list<string> kept out of the audit payload: the clear value never enters the trail */
    protected array $auditExclude = ['patient_name'];

    /**
     * @param  array<string, mixed>  $attributes
     * @return array<string, mixed>
     */
    public function auditPayload(array $attributes): array
    {
        return array_diff_key($attributes, array_flip($this->auditExclude));
    }

    protected function casts(): array
    {
        return [
            'expiry_date' => 'date',
            'implanted_at' => 'datetime',
            'is_consignment' => 'boolean',
            'unit_cost' => 'decimal:2',
            'quantity' => 'integer',
            'patient_name' => EncryptedField::class,
        ];
    }

    /** @return BelongsTo<SurgicalProcedure, $this> */
    public function procedure(): BelongsTo
    {
        return $this->belongsTo(SurgicalProcedure::class, 'surgical_procedure_id');
    }

    /** @return BelongsTo<ImplantStockLot, $this> */
    public function stockLot(): BelongsTo
    {
        return $this->belongsTo(ImplantStockLot::class, 'implant_stock_lot_id');
    }
}
