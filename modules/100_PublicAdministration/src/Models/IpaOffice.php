<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Enterprise\MultiTenant\Concerns\AllowsGlobalRecords;
use Illuminate\Database\Eloquent\Builder;

/**
 * A billing office of the IPA registry (Indice delle Pubbliche Amministrazioni): its Codice Univoco Ufficio, the administration it belongs to and the state of
 * its e-invoicing service. Global rows (null tenant) are the public registry synchronised by the console command; the rows of a company are its own imports.
 *
 * @property string $office_code
 * @property string|null $office_name
 * @property string|null $administration_code
 * @property string|null $administration_name
 * @property string|null $fiscal_code
 * @property string|null $city
 * @property string|null $province
 * @property string|null $pec
 * @property bool $is_healthcare
 * @property bool $e_invoicing_active
 * @property bool|null $split_payment_applicable
 * @property string $status
 * @property string $source
 * @property CarbonInterface|null $synced_at
 * @property array<string, mixed>|null $raw
 */
final class IpaOffice extends BaseEnterpriseModel
{
    use AllowsGlobalRecords;

    protected $table = 'ipa_offices';

    protected function casts(): array
    {
        return [
            'is_healthcare' => 'boolean',
            'e_invoicing_active' => 'boolean',
            'split_payment_applicable' => 'boolean',
            'synced_at' => 'datetime',
            'raw' => 'array',
        ];
    }

    /**
     * Only the rows of one owner: those of the company, or the global ones (null) when no company is given. A company never writes on a global row (the shared
     * registry), it keeps its own row beside it, which then wins the lookups.
     *
     * @param  Builder<IpaOffice>  $query
     */
    public function scopeOwnedBy(Builder $query, ?string $tenantId): void
    {
        if ($tenantId === null) {
            $query->whereNull('tenant_id');

            return;
        }

        $query->where('tenant_id', $tenantId);
    }

    public function isActive(): bool
    {
        return $this->status === 'active' && $this->e_invoicing_active;
    }
}
