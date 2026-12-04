<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\TaxPaymentCompliance\Models\TaxpayerProfile;

/** The fiscal identity of the tenant: F24 header, INPS / INAIL offices, Swiss canton and VAT method, debit IBAN and the overdue tax rolls flag. */
final readonly class TaxpayerProfileService
{
    public function __construct(private TenantContext $tenantContext) {}

    /** The profile of the tenant; an empty (unsaved) one when nothing was entered yet. */
    public function current(): TaxpayerProfile
    {
        return TaxpayerProfile::query()->first() ?? new TaxpayerProfile([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'country' => 'IT',
            'swiss_vat_method' => 'not_applicable',
            'overdue_tax_rolls_amount' => '0.00',
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function save(array $data, ?string $userId): TaxpayerProfile
    {
        $profile = TaxpayerProfile::query()->first();

        if ($profile === null) {
            return TaxpayerProfile::create($data + ['tenant_id' => (string) $this->tenantContext->getTenantId(), 'created_by' => $userId]);
        }

        $profile->update($data);

        return $profile->refresh();
    }
}
