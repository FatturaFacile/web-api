<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * One recorded value (or pass/fail, photo, document) of a parameter on one sampled unit of an inspection.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $inspection_id
 * @property string $parameter_id
 * @property int $sample_index
 * @property string|null $measured_value
 * @property bool|null $passed
 * @property string|null $note
 * @property string|null $attachment_path
 * @property string|null $attachment_name
 * @property string|null $attachment_mime
 */
final class QiInspectionMeasurement extends BaseEnterpriseModel
{
    protected $table = 'qi_inspection_measurements';

    protected function casts(): array
    {
        return ['sample_index' => 'integer', 'passed' => 'boolean'];
    }

    /**
     * @return BelongsTo<QiInspection, $this>
     */
    public function inspection(): BelongsTo
    {
        return $this->belongsTo(QiInspection::class, 'inspection_id');
    }

    /**
     * @return BelongsTo<QiCheckParameter, $this>
     */
    public function parameter(): BelongsTo
    {
        return $this->belongsTo(QiCheckParameter::class, 'parameter_id');
    }
}
