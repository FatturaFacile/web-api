<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class MeteredConsumption extends BaseSchoolModel
{
    protected $table = 'school_metered_consumptions';

    protected $fillable = [
        'tenant_id',
        'contract_id',
        'service_type',
        'consumption_date',
        'description',
        'quantity',
        'unit_price_cents',
        'total_cents',
        'billed_installment_id',
    ];

    protected $casts = [
        'consumption_date' => 'date',
        'quantity' => 'integer',
        'unit_price_cents' => 'integer',
        'total_cents' => 'integer',
    ];

    /**
     * @return BelongsTo<StudentEnrollmentContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(StudentEnrollmentContract::class, 'contract_id');
    }
}
