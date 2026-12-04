<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * An operator action on the goods of a return: receipt at the dock, inspection with its disposition and photos (web workbench or the mobile
 * WMS scanner), with the stock movement and supplier return it produced.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $rma_id
 * @property string|null $rma_line_id
 * @property string $action
 * @property string $source
 * @property string $quantity
 * @property string|null $disposition
 * @property list<array<string, mixed>>|null $photos
 * @property string|null $notes
 * @property string|null $stock_movement_id
 * @property string|null $supplier_return_id
 * @property string|null $operator_id
 */
final class RmaInspectionLog extends BaseEnterpriseModel
{
    public const string ActionReceive = 'receive';

    public const string ActionInspect = 'inspect';

    protected $table = 'rma_inspection_logs';

    protected function casts(): array
    {
        return ['quantity' => 'decimal:4', 'photos' => 'array'];
    }

    /**
     * @return BelongsTo<RmaAuthorization, $this>
     */
    public function rma(): BelongsTo
    {
        return $this->belongsTo(RmaAuthorization::class, 'rma_id');
    }
}
