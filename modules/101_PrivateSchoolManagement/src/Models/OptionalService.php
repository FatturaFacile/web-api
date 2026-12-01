<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;

class OptionalService extends BaseSchoolModel
{
    protected $table = 'school_optional_services';

    protected $fillable = [
        'tenant_id',
        'contract_id',
        'service_type',
        'name',
        'billing_mode',
        'unit_price_cents',
        'quantity',
        'total_cents',
        'is_active',
    ];

    protected $casts = [
        'unit_price_cents' => 'integer',
        'quantity' => 'integer',
        'total_cents' => 'integer',
        'is_active' => 'boolean',
    ];

    /**
     * @return BelongsTo<StudentEnrollmentContract, $this>
     */
    public function contract(): BelongsTo
    {
        return $this->belongsTo(StudentEnrollmentContract::class, 'contract_id');
    }
}
