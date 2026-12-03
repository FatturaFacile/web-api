<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Official catalog of Italian border municipalities within 20 km of Swiss cantons
 * per the 1974 and 2023/2024 CH-IT Cross-Border Fiscal Agreements.
 */
final class BorderMunicipality extends Model
{
    use HasUuids;

    protected $table = 'border_municipalities';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return [
            'is_within_20km' => 'boolean',
        ];
    }
}
