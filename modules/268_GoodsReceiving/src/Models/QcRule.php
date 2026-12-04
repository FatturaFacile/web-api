<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\GoodsReceiving\Enums\QcScope;

/**
 * Incoming quality-control protocol of an item, an item category or a supplier: its goods are quarantined until inspected.
 *
 * @property string $id
 * @property QcScope $scope_type
 * @property string $scope_id
 * @property bool $is_required
 * @property string|null $notes
 */
final class QcRule extends BaseEnterpriseModel
{
    protected $table = 'goods_receiving_qc_rules';

    protected function casts(): array
    {
        return [
            'scope_type' => QcScope::class,
            'is_required' => 'boolean',
        ];
    }
}
