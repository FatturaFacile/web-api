<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Carbon\CarbonInterface;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Aggregate Root: SchoolTuitionInstallment
 *
 * @property string $contract_id
 * @property string|null $guardian_id
 * @property int $installment_number
 * @property CarbonInterface $due_date
 * @property int $amount_cents
 * @property int $stamp_duty_cents
 * @property int $paid_amount_cents
 * @property string $status
 * @property string $payment_rail
 * @property string|null $payment_reference
 * @property string $vat_exemption_code
 * @property CarbonInterface|null $paid_at
 * @property bool $is_eligible_730
 * @property bool $is_voluntary_donation
 */
class SchoolTuitionInstallment extends BaseSchoolModel
{
    protected $table = 'school_tuition_installments';

    protected $fillable = [
        'tenant_id',
        'contract_id',
        'guardian_id',
        'installment_number',
        'due_date',
        'amount_cents',
        'stamp_duty_cents',
        'paid_amount_cents',
        'status',
        'payment_rail',
        'payment_reference',
        'vat_exemption_code',
        'invoice_number',
        'issued_at',
        'paid_at',
        'tax_year',
        'is_eligible_730',
        'is_voluntary_donation',
    ];

    protected $casts = [
        'installment_number' => 'integer',
        'due_date' => 'date',
        'amount_cents' => 'integer',
        'stamp_duty_cents' => 'integer',
        'paid_amount_cents' => 'integer',
        'issued_at' => 'datetime',
        'paid_at' => 'datetime',
        'tax_year' => 'integer',
        'is_eligible_730' => 'boolean',
        'is_voluntary_donation' => 'boolean',
    ];

    /**
     * @return BelongsTo<StudentEnrollmentContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(StudentEnrollmentContract::class, 'contract_id');
    }

    /**
     * @return BelongsTo<StudentGuardian, $this>
     */
    public function guardian(): BelongsTo
    {
        return $this->belongsTo(StudentGuardian::class, 'guardian_id');
    }
}
