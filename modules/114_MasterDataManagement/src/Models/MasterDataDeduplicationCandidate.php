<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\MasterDataManagement\Domain\Enums\ResolutionAction;

/**
 * MasterDataDeduplicationCandidate: one entry of the persistent review queue — a stored partner, the partner (stored or incoming) that looks like
 * it, the weighted score and the reasons, and what the reviewer decided.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $existing_partner_id
 * @property string|null $other_partner_id
 * @property array<string, mixed> $incoming_partner_payload
 * @property float $similarity_score_percentage
 * @property list<string> $match_reasons
 * @property string $source batch_scan | pre_save
 * @property ResolutionAction $resolution_action
 * @property string|null $resolved_by_user_id
 * @property Carbon|null $resolved_at
 * @property Carbon|null $created_at
 */
final class MasterDataDeduplicationCandidate extends Model
{
    use BelongsToTenant, HasUuidV7;

    protected $table = 'master_data_deduplication_candidates';

    protected $keyType = 'string';

    public $incrementing = false;

    protected $guarded = ['id', 'created_at', 'updated_at'];

    protected function casts(): array
    {
        return [
            'incoming_partner_payload' => 'array',
            'match_reasons' => 'array',
            'similarity_score_percentage' => 'float',
            'resolution_action' => ResolutionAction::class,
            'resolved_at' => 'datetime',
        ];
    }
}
