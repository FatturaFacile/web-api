<?php

declare(strict_types=1);

namespace Modules\ScrapMetalTrading\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

class LmeDailyQuote extends Model
{
    use BelongsToTenant;
    use HasUuids;

    protected $table = 'lme_daily_quotes';

    protected $fillable = [
        'tenant_id',
        'quote_date',
        'metal_code',
        'metal_name',
        'price_usd_per_ton',
        'eur_usd_rate',
        'eur_chf_rate',
        'is_manual_override',
        'source',
    ];

    protected $casts = [
        'quote_date' => 'date:Y-m-d',
        'price_usd_per_ton' => 'float',
        'eur_usd_rate' => 'float',
        'eur_chf_rate' => 'float',
        'is_manual_override' => 'boolean',
    ];
}
