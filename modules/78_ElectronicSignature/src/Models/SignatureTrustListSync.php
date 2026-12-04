<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * One run of the trusted-list synchronisation for a source: how many anchors it stored or why it failed.
 *
 * @property string $id
 * @property string $source
 * @property string $status
 * @property int $anchors_count
 * @property string|null $error
 * @property Carbon $synced_at
 */
final class SignatureTrustListSync extends Model
{
    use HasUuids;

    protected $table = 'signature_trust_list_syncs';

    protected $guarded = [];

    /**
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return ['anchors_count' => 'integer', 'synced_at' => 'datetime'];
    }
}
