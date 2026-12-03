<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\TransferPricing\Domain\Enums\AgreementStatus;
use Modules\TransferPricing\Domain\Enums\AllocationDriver;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\ServiceCategory;
use Modules\TransferPricing\Domain\Enums\TpMethod;

/**
 * Contract between the provider entity (the active tenant) and one recipient entity of the group.
 *
 * @property string|null $group_id
 * @property string|null $provider_company_id
 * @property string $provider_tenant_id
 * @property string|null $recipient_company_id
 * @property string $recipient_tenant_id
 * @property string|null $recipient_contact_id
 * @property string $contract_code
 * @property string $title
 * @property ServiceCategory $service_category
 * @property TpMethod $tp_method
 * @property string $markup_percentage
 * @property AllocationDriver $allocation_driver
 * @property array<string, mixed>|null $driver_certified_values
 * @property string|null $benefit_test_description
 * @property bool $benefit_test_verified
 * @property list<array<string, mixed>>|null $benefit_test_checklist
 * @property list<string>|null $shared_cost_center_ids
 * @property list<array<string, mixed>>|null $classification_rules
 * @property string $currency
 * @property string $vat_rate
 * @property JurisdictionAxis $jurisdiction_axis
 * @property CarbonInterface $effective_from
 * @property CarbonInterface|null $effective_to
 * @property AgreementStatus $status
 * @property string|null $contract_attachment_path
 * @property string|null $notes
 */
final class IntercompanyAgreement extends BaseEnterpriseModel
{
    protected $table = 'tp_intercompany_agreements';

    protected function casts(): array
    {
        return [
            'service_category' => ServiceCategory::class,
            'tp_method' => TpMethod::class,
            'allocation_driver' => AllocationDriver::class,
            'jurisdiction_axis' => JurisdictionAxis::class,
            'status' => AgreementStatus::class,
            'markup_percentage' => 'decimal:4',
            'vat_rate' => 'decimal:2',
            'driver_certified_values' => 'array',
            'benefit_test_checklist' => 'array',
            'shared_cost_center_ids' => 'array',
            'classification_rules' => 'array',
            'benefit_test_verified' => 'boolean',
            'effective_from' => 'date',
            'effective_to' => 'date',
        ];
    }

    public function coversPeriod(CarbonInterface $start, CarbonInterface $end): bool
    {
        return $this->effective_from->lte($end) && ($this->effective_to === null || $this->effective_to->gte($start));
    }
}
