<?php

declare(strict_types=1);

namespace Modules\Transportation\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * A billed amount of a carrier invoice, linked to the transport order it pays, with the variance found by the audit.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $freight_invoice_id
 * @property string|null $transport_order_id
 * @property string|null $description
 * @property string $billed_amount
 * @property string|null $expected_amount
 * @property string|null $variance_amount
 * @property string|null $variance_percent
 * @property string $audit_status
 * @property string|null $billed_weight_kg
 * @property string|null $expected_weight_kg
 * @property string|null $chargeable_weight_kg
 * @property string|null $weight_variance_kg
 * @property string|null $weight_finding
 * @property string|null $purchase_order_id
 * @property string|null $delivery_note_reference
 */
final class TmsFreightInvoiceLine extends BaseEnterpriseModel
{
    /** @var list<string> */
    public const array AuditStatuses = ['pending', 'matched', 'over_billed', 'under_billed', 'weight_discrepancy', 'unmatched'];

    public const string Pending = 'pending';

    public const string Matched = 'matched';

    public const string OverBilled = 'over_billed';

    public const string UnderBilled = 'under_billed';

    public const string WeightDiscrepancy = 'weight_discrepancy';

    public const string Unmatched = 'unmatched';

    /** Weight findings: the billed weight is above or below the expected chargeable weight beyond the tolerance of the carrier. */
    public const string Overweight = 'overweight';

    public const string Underweight = 'underweight';

    protected $table = 'tms_freight_invoice_lines';

    protected function casts(): array
    {
        return [
            'billed_amount' => 'decimal:2',
            'expected_amount' => 'decimal:2',
            'variance_amount' => 'decimal:2',
            'variance_percent' => 'decimal:2',
            'billed_weight_kg' => 'decimal:3',
            'expected_weight_kg' => 'decimal:3',
            'chargeable_weight_kg' => 'decimal:3',
            'weight_variance_kg' => 'decimal:3',
        ];
    }

    /**
     * @return BelongsTo<TmsTransportOrder, $this>
     */
    public function transportOrder(): BelongsTo
    {
        return $this->belongsTo(TmsTransportOrder::class, 'transport_order_id');
    }
}
