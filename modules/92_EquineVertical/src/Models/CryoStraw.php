<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Frozen semen straws of a stallion batch in a goblet of a canister of a liquid nitrogen tank.
 *
 * @property string $tank_code
 * @property string $canister_number
 * @property string $goblet_color_code
 * @property string $stallion_name
 * @property string|null $stallion_ueln
 * @property string $batch_code
 * @property int $straws_available
 * @property int $straws_reserved
 */
final class CryoStraw extends BaseEnterpriseModel
{
    protected $table = 'equine_cryo_straws';

    protected function casts(): array
    {
        return [
            'straws_available' => 'integer',
            'straws_reserved' => 'integer',
        ];
    }
}
