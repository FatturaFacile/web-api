<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Relations\Pivot;

/**
 * Link row between an 8D investigation and a non-conformance report. The table has a UUID primary key, so the pivot
 * generates it when the link is attached.
 */
final class QiEightDNcrLink extends Pivot
{
    use HasUuids;

    public $incrementing = false;

    protected $table = 'qi_eight_d_ncr';

    protected $keyType = 'string';
}
