<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Modules\Controlling\Models\AnalyticalCostCenter;
use Modules\CorporateGroup\Models\Company;
use Modules\GeneralLedger\Models\ConsolidationGroup;
use Modules\GeneralLedger\Models\ConsolidationMember;
use Modules\TransferPricing\Domain\Enums\AgreementStatus;
use Modules\TransferPricing\Domain\Enums\AllocationDriver;
use Modules\TransferPricing\Domain\Enums\CenterType;
use Modules\TransferPricing\Domain\Enums\CorridorStatus;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\DossierStatus;
use Modules\TransferPricing\Domain\Enums\InternalPricingRule;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\ProfitLevelIndicator;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;
use Modules\TransferPricing\Domain\Enums\ServiceCategory;
use Modules\TransferPricing\Domain\Enums\TpMethod;

/**
 * Lookups of the module: the enumerations (labels come from the translations served by the API, never from the client), the entities of the group, the
 * shared cost centers and the customer contacts that stand for the recipients.
 */
final class TransferPricingDictionary
{
    /** Profit level indicator tested by default for each OECD method. */
    public const array PLI_BY_METHOD = [
        'COST_PLUS' => 'NET_COST_PLUS', 'TNMM' => 'ROS', 'RESALE_MINUS' => 'ROS', 'PROFIT_SPLIT' => 'ROCE', 'CUP' => 'NET_COST_PLUS',
    ];

    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @return array<string, mixed>
     */
    public function responsibilityCenters(): array
    {
        return [
            'center_types' => CenterType::values(),
            'pricing_rules' => InternalPricingRule::values(),
            'cost_centers' => $this->costCenters(),
            'companies' => $this->companies(),
            'currencies' => ['CHF', 'EUR'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function transferPricing(): array
    {
        return [
            'service_categories' => ServiceCategory::values(),
            'tp_methods' => TpMethod::values(),
            'allocation_drivers' => AllocationDriver::values(),
            'agreement_statuses' => AgreementStatus::values(),
            'profit_level_indicators' => ProfitLevelIndicator::values(),
            'jurisdiction_axes' => JurisdictionAxis::values(),
            'run_types' => RunType::values(),
            'run_statuses' => RunStatus::values(),
            'cost_classifications' => CostClassification::values(),
            'corridor_statuses' => CorridorStatus::values(),
            'dossier_statuses' => DossierStatus::values(),
            'period_kinds' => ['MONTHLY', 'QUARTERLY', 'ANNUAL', 'YEAR_END'],
            'defaults' => [
                'corridor_buffer_pct' => (float) config('transfer_pricing.corridor_buffer_pct', 10),
                'default_markup_pct' => (float) config('transfer_pricing.default_markup_pct', 5),
            ],
            'entities' => $this->entities(),
            'cost_centers' => $this->costCenters(),
            'contacts' => $this->contacts(),
            'currencies' => ['CHF', 'EUR'],
            'pli_by_method' => self::PLI_BY_METHOD,
        ];
    }

    /**
     * @return list<array{id: string, code: string, name: string}>
     */
    private function costCenters(): array
    {
        return AnalyticalCostCenter::query()->orderBy('code')->get(['id', 'code', 'name'])
            ->map(static fn (AnalyticalCostCenter $center): array => ['id' => (string) $center->getKey(), 'code' => (string) $center->code, 'name' => (string) $center->getAttribute('name')])
            ->all();
    }

    /**
     * @return list<array{id: string, name: string, country: string, currency: string}>
     */
    private function companies(): array
    {
        return Company::query()->where('is_active', true)->orderBy('legal_name')->get()
            ->map(static fn (Company $company): array => [
                'id' => (string) $company->getKey(), 'name' => (string) $company->getAttribute('legal_name'),
                'country' => (string) $company->getAttribute('country'), 'currency' => (string) $company->getAttribute('currency'),
            ])->all();
    }

    /**
     * The entities of the consolidation groups of the active tenant (parent first), with the group they belong to.
     *
     * @return list<array{tenant_id: string, name: string, group_id: string|null, group_name: string|null}>
     */
    private function entities(): array
    {
        $entities = [];
        $own = (string) $this->tenants->getTenantId();

        foreach (ConsolidationGroup::query()->orderBy('name')->get() as $group) {
            $ids = [(string) $group->tenant_id];

            foreach (ConsolidationMember::withoutGlobalScopes()->where('group_id', $group->getKey())->where('tenant_id', $group->tenant_id)->pluck('member_tenant_id') as $memberId) {
                $ids[] = (string) $memberId;
            }

            $names = Tenant::withoutGlobalScopes()->whereIn('id', $ids)->pluck('name', 'id');

            foreach (array_values(array_unique($ids)) as $id) {
                $entities[$group->getKey().'|'.$id] = ['tenant_id' => $id, 'name' => (string) ($names[$id] ?? $id), 'group_id' => (string) $group->getKey(), 'group_name' => (string) $group->name];
            }
        }

        if (array_filter($entities, static fn (array $entity): bool => $entity['tenant_id'] === $own) === []) {
            $name = Tenant::withoutGlobalScopes()->whereKey($own)->value('name');
            $entities['own|'.$own] = ['tenant_id' => $own, 'name' => (string) ($name ?? $own), 'group_id' => null, 'group_name' => null];
        }

        return array_values($entities);
    }

    /**
     * @return list<array{id: string, name: string}>
     */
    private function contacts(): array
    {
        $expression = (new Contact)->gridColumns()['name'];

        return Contact::query()->where('type', 'customer')->selectRaw('contacts.id AS id, '.$expression.' AS label')->orderBy('label')->limit(500)->get()
            ->map(static fn (Contact $contact): array => ['id' => (string) $contact->getAttribute('id'), 'name' => (string) $contact->getAttribute('label')])
            ->all();
    }
}
