<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * A generated EN 10204 certificate (2.1 declaration of compliance or 3.1 inspection certificate) of an inspection, in one locale.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $number
 * @property string $inspection_id
 * @property string $certificate_type
 * @property string $locale
 * @property string $file_path
 * @property int $file_size
 * @property string|null $delivery_note_id
 * @property string|null $generated_by
 * @property Carbon|null $generated_at
 */
final class QiCertificate extends BaseEnterpriseModel
{
    protected $table = 'qi_certificates';

    protected function casts(): array
    {
        return ['file_size' => 'integer', 'generated_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<QiInspection, $this>
     */
    public function inspection(): BelongsTo
    {
        return $this->belongsTo(QiInspection::class, 'inspection_id');
    }
}
