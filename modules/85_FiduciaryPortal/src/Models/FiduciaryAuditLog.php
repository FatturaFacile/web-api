<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Models;

use App\Support\Database\Concerns\ProtectsRecords;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\BelongsToCompany;
use Illuminate\Database\Query\Builder;
use Illuminate\Support\Carbon;
use Modules\FiduciaryPortal\Models\Support\AppendOnlyBuilder;

/**
 * Dedicated audit log for external fiduciary actions and blocked mutations on locked periods. Append-only and
 * hash-chained per tenant: each entry carries a sequence, the hash of the previous entry and its own SHA-256 hash.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $actor_user_id
 * @property string|null $actor_name
 * @property string|null $actor_role
 * @property string $action
 * @property string|null $target_type
 * @property string|null $target_id
 * @property string|null $target_reference
 * @property string $summary
 * @property array<string, mixed>|null $metadata_json
 * @property string|null $ip_address
 * @property int|null $sequence
 * @property string|null $prev_hash
 * @property string|null $hash
 * @property Carbon|null $created_at
 */
final class FiduciaryAuditLog extends BaseEnterpriseModel
{
    use BelongsToCompany;
    use ProtectsRecords;

    protected $table = 'fiduciary_audit_logs';

    protected function recordProtectionViolation(string $operation): ?string
    {
        return match ($operation) {
            'update' => 'Fiduciary audit entries are append-only.',
            'delete' => 'Fiduciary audit entries cannot be deleted.',
            default => null,
        };
    }

    /**
     * Every mass update or delete is refused: the entries are only ever inserted.
     *
     * @param  Builder  $query
     * @return AppendOnlyBuilder<static>
     */
    public function newEloquentBuilder($query): AppendOnlyBuilder
    {
        return new AppendOnlyBuilder($query);
    }

    protected function casts(): array
    {
        return [
            'metadata_json' => 'array',
            'sequence' => 'integer',
        ];
    }
}
