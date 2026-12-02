<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

/**
 * The front or back scan of the physical instrument.
 *
 * @property string $portfolio_effect_id
 * @property string $side
 * @property string $storage_path
 * @property string $original_name
 * @property string $mime_type
 * @property int $size_bytes
 * @property string $sha256
 */
final class EffectAttachment extends BaseEnterpriseModel
{
    public const string FRONT = 'FRONT';

    public const string BACK = 'BACK';

    protected $table = 'portfolio_effect_attachments';

    protected function casts(): array
    {
        return ['size_bytes' => 'integer'];
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function effect(): BelongsTo
    {
        return $this->belongsTo(PortfolioEffect::class, 'portfolio_effect_id');
    }
}
