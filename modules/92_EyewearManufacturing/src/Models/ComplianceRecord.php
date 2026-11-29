<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\EyewearManufacturing\Domain\Enums\ComplianceFramework;

/**
 * Declaration of conformity (EU MDR 2017/745 or PPE 2016/425) with the UDI label payloads and the multilingual filter leaflet.
 *
 * @property string $model_id
 * @property ComplianceFramework $framework
 * @property string $standard
 * @property int|null $filter_category
 * @property string $declaration_number
 * @property Carbon $issued_on
 * @property array<int|string, mixed> $declaration
 * @property array<int|string, mixed> $udi_labels
 * @property array<int|string, mixed>|null $leaflet
 * @property string|null $generated_by
 */
final class ComplianceRecord extends BaseEnterpriseModel
{
    protected $table = 'eyewear_udi_compliance_records';

    protected function casts(): array
    {
        return [
            'framework' => ComplianceFramework::class,
            'filter_category' => 'integer',
            'issued_on' => 'date:Y-m-d',
            'declaration' => 'array',
            'udi_labels' => 'array',
            'leaflet' => 'array',
        ];
    }

    /**
     * @return BelongsTo<CollectionModel, $this>
     */
    public function model(): BelongsTo
    {
        return $this->belongsTo(CollectionModel::class, 'model_id');
    }
}
