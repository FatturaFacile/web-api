<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Models;

use App\Models\Tenant;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;

/**
 * Membership of a company (member_tenant_id) in a consortium, with its consent. The row is owned by the coordinating company (tenant_id); the member
 * company answers its invitation through the invitation endpoints, which look the row up by member_tenant_id.
 *
 * @property string $consortium_id
 * @property string $member_tenant_id
 * @property string $status
 * @property float|null $share_pct
 * @property bool $is_coordinator
 * @property string|null $invited_by
 * @property Carbon|null $invited_at
 * @property string|null $consented_by
 * @property Carbon|null $consented_at
 * @property Carbon|null $withdrawn_at
 */
final class ConsortiumMember extends BaseEnterpriseModel
{
    protected $table = 'purchasing_consortium_members';

    protected function casts(): array
    {
        return [
            'share_pct' => 'float',
            'is_coordinator' => 'boolean',
            'invited_at' => 'datetime',
            'consented_at' => 'datetime',
            'withdrawn_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<PurchasingConsortium, $this>
     */
    public function consortium(): BelongsTo
    {
        return $this->belongsTo(PurchasingConsortium::class, 'consortium_id');
    }

    /**
     * @return BelongsTo<Tenant, $this>
     */
    public function memberTenant(): BelongsTo
    {
        return $this->belongsTo(Tenant::class, 'member_tenant_id');
    }
}
