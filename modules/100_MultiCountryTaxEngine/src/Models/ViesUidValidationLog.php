<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Models;

use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * @property Carbon $validated_at
 */
final class ViesUidValidationLog extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'vies_uid_validation_logs';

    protected $fillable = [
        'tenant_id',
        'country_code',
        'vat_number',
        'registry_type',
        'is_valid',
        'trader_name',
        'trader_address',
        'consultation_number',
        'source',
        'raw_response',
        'validated_at',
        'expires_at',
    ];

    protected function casts(): array
    {
        return [
            'is_valid' => 'boolean',
            'raw_response' => 'array',
            'validated_at' => 'datetime',
            'expires_at' => 'datetime',
        ];
    }
}
