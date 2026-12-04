<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Models;

use Enterprise\Foundation\Concerns\HasUuidV7;
use Enterprise\MultiTenant\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * PartnerMergeAuditRecord: immutable proof of one partner merge — the snapshot of the absorbed partner, which side won each field and how many
 * documents moved to the survivor. Never updated or soft deleted.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $survivor_partner_id
 * @property string $absorbed_partner_id
 * @property array<string, mixed> $absorbed_partner_snapshot
 * @property array<string, mixed> $field_resolution_map
 * @property int $reassigned_invoices_count
 * @property int $reassigned_orders_count
 * @property int $reassigned_ledger_entries_count
 * @property array<string, mixed> $reassigned_relations_summary
 * @property string|null $executed_by_user_id
 * @property Carbon|null $created_at
 */
final class PartnerMergeAuditRecord extends Model
{
    use BelongsToTenant, HasUuidV7;

    public const UPDATED_AT = null;

    protected $table = 'partner_merge_audit_records';

    protected $keyType = 'string';

    public $incrementing = false;

    protected $guarded = ['id', 'created_at'];

    protected function casts(): array
    {
        return [
            'absorbed_partner_snapshot' => 'array',
            'field_resolution_map' => 'array',
            'reassigned_relations_summary' => 'array',
            'reassigned_invoices_count' => 'integer',
            'reassigned_orders_count' => 'integer',
            'reassigned_ledger_entries_count' => 'integer',
            'created_at' => 'datetime',
        ];
    }
}
