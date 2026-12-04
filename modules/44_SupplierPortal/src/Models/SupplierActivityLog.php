<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * One entry of the supplier activity log: who did what on the portal, from which address and browser, with the values
 * before and after and their difference. Entries are only ever added.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string|null $supplier_id
 * @property string|null $portal_access_token_id
 * @property string $actor_type
 * @property string|null $actor_id
 * @property string $action
 * @property string|null $subject_type
 * @property string|null $subject_id
 * @property string|null $ip_address
 * @property string|null $user_agent
 * @property array<string, mixed>|null $payload_before
 * @property array<string, mixed>|null $payload_after
 * @property array<string, mixed>|null $diff
 * @property Carbon $created_at
 */
final class SupplierActivityLog extends Model
{
    use BelongsToTenant, HasUuids;

    public $timestamps = false;

    protected $table = 'sp_activity_logs';

    protected $guarded = ['id'];

    protected function casts(): array
    {
        return ['payload_before' => 'array', 'payload_after' => 'array', 'diff' => 'array', 'created_at' => 'datetime'];
    }
}
