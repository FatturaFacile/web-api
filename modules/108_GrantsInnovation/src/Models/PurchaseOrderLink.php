<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * Link of a purchase order to a subsidised project: the order carries the CUP and the statutory clause of the project.
 *
 * @property string $project_id
 * @property string $purchase_order_id
 * @property CarbonInterface|null $annotated_at
 */
final class PurchaseOrderLink extends BaseEnterpriseModel
{
    protected $table = 'grants_purchase_order_links';

    protected function casts(): array
    {
        return [
            'annotated_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<InnovationProject, $this> */
    public function project(): BelongsTo
    {
        return $this->belongsTo(InnovationProject::class, 'project_id');
    }
}
