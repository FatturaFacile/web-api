<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;

/**
 * Last number issued per notary, year and series (the series `collection` numbers the collected deeds). Locked while a number is issued.
 *
 * @property string $notary_code
 * @property int $year
 * @property string $series
 * @property int $last_number
 */
final class RepertorySequence extends BaseEnterpriseModel
{
    protected $table = 'notary_repertory_sequences';

    protected function casts(): array
    {
        return ['year' => 'integer', 'last_number' => 'integer'];
    }
}
