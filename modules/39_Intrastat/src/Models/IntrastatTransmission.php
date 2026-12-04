<?php

declare(strict_types=1);

namespace Modules\Intrastat\Models;

use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * One attempt to transmit an INTRA list to the customs telematic service.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $declaration_id
 * @property string $channel
 * @property string $file_name
 * @property string $content_sha256
 * @property string $status
 * @property string|null $protocol_number
 * @property string|null $detail
 * @property Carbon $attempted_at
 * @property string|null $attempted_by
 */
final class IntrastatTransmission extends IntrastatRecord
{
    public const string Sent = 'sent';

    public const string Delivered = 'delivered';

    public const string Failed = 'failed';

    protected $table = 'intrastat_transmissions';

    protected function casts(): array
    {
        return ['attempted_at' => 'datetime'];
    }

    /**
     * @return BelongsTo<IntrastatDeclaration, $this>
     */
    public function declaration(): BelongsTo
    {
        return $this->belongsTo(IntrastatDeclaration::class, 'declaration_id');
    }
}
