<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Daily stable diary entry of a box.
 *
 * @property string $box_id
 * @property string|null $dossier_id
 * @property Carbon $entry_date
 * @property string $entry
 * @property string|null $author_id
 */
final class StableDiaryEntry extends BaseEnterpriseModel
{
    protected $table = 'equine_stable_diary_entries';

    protected function casts(): array
    {
        return [
            'entry_date' => 'date:Y-m-d',
        ];
    }

    /**
     * @return BelongsTo<StableBox, $this>
     */
    public function box(): BelongsTo
    {
        return $this->belongsTo(StableBox::class, 'box_id');
    }
}
