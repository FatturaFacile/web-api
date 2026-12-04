<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A request of a supplier to change its company data; applied to the supplier only when the buyer approves it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property array<string, mixed> $current_values
 * @property array<string, mixed> $requested_values
 * @property string|null $reason
 * @property string $status
 * @property string|null $decided_by
 * @property Carbon|null $decided_at
 * @property string|null $decision_note
 */
final class SupplierProfileChange extends BaseEnterpriseModel
{
    public const string Pending = 'pending';

    public const string Approved = 'approved';

    public const string Rejected = 'rejected';

    public const array Statuses = [self::Pending, self::Approved, self::Rejected];

    /**
     * Company data a supplier may ask to change from the portal (bank details have their own, stricter flow).
     *
     * @var list<string>
     */
    public const array Fields = ['company_name', 'email', 'phone', 'pec', 'sdi_code'];

    protected $table = 'sp_profile_changes';

    protected function casts(): array
    {
        return ['current_values' => 'array', 'requested_values' => 'array', 'decided_at' => 'datetime'];
    }
}
