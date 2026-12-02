<?php

declare(strict_types=1);

namespace Modules\QualityMaintenance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Quality\Models\QmsNonconformity;

/**
 * Link between an 8D report and a non-conformity.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $eight_d_id
 * @property string $ncr_id
 */
final class EightDNcrLink extends BaseEnterpriseModel
{
    protected $table = 'qmc_eight_d_ncr';

    /**
     * @return BelongsTo<EightDReport, $this>
     */
    public function report(): BelongsTo
    {
        return $this->belongsTo(EightDReport::class, 'eight_d_id');
    }

    /**
     * @return BelongsTo<QmsNonconformity, $this>
     */
    public function ncr(): BelongsTo
    {
        return $this->belongsTo(QmsNonconformity::class, 'ncr_id');
    }
}
