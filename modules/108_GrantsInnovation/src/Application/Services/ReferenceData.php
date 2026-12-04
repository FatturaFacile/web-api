<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Application\Services;

use Illuminate\Support\Collection;
use Modules\GrantsInnovation\Domain\Enums\ComplianceStatus;
use Modules\GrantsInnovation\Domain\Enums\ContributionType;
use Modules\GrantsInnovation\Domain\Enums\DossierStatus;
use Modules\GrantsInnovation\Domain\Enums\EnergyTier;
use Modules\GrantsInnovation\Domain\Enums\GseStatus;
use Modules\GrantsInnovation\Domain\Enums\Light;
use Modules\GrantsInnovation\Domain\Enums\Pillar;
use Modules\GrantsInnovation\Domain\Enums\ProjectStatus;
use Modules\GrantsInnovation\Domain\Enums\ProjectType;
use Modules\GrantsInnovation\Domain\Enums\PvTier;
use Modules\GrantsInnovation\Domain\Enums\QuotaStatus;
use Modules\GrantsInnovation\Domain\Enums\TimesheetStatus;
use Modules\GrantsInnovation\Domain\Services\RegularizationPlanner;
use Modules\GrantsInnovation\Models\LookupValue;

/**
 * Reference values seeded in grants_lookup_values: Innosuisse hourly caps per role, F24 tax codes, academic partners and the statutory clause template of
 * every funding scheme. A company can override a global row by creating its own row with the same kind and code.
 */
final class ReferenceData
{
    public const string KIND_CAP = 'innosuisse_cap';

    public const string KIND_F24 = 'f24_tax_code';

    public const string KIND_PARTNER = 'academic_partner';

    public const string KIND_CLAUSE = 'statutory_clause';

    /**
     * @return Collection<int, LookupValue>
     */
    public function values(string $kind): Collection
    {
        // Company rows win over the global row with the same code.
        return LookupValue::query()->where('kind', $kind)->where('is_active', true)->orderBy('sort_order')
            ->get()->sortByDesc(static fn (LookupValue $row): int => $row->tenant_id === null ? 0 : 1)->unique('code')->sortBy('sort_order')->values();
    }

    public function value(string $kind, string $code): ?LookupValue
    {
        return $this->values($kind)->firstWhere('code', $code);
    }

    /** Maximum hourly rate (CHF) Innosuisse accepts for the role category, null when the category has no cap. */
    public function innosuisseCap(?string $roleCategory): ?float
    {
        if ($roleCategory === null || $roleCategory === '') {
            return null;
        }

        $row = $this->value(self::KIND_CAP, $roleCategory);

        return $row?->numeric_value === null ? null : (float) $row->numeric_value;
    }

    /** Statutory wording the orders and invoices of the scheme must carry. */
    public function clauseTemplate(ProjectType $type): ?string
    {
        return $this->value(self::KIND_CLAUSE, $type->value)?->text_value;
    }

    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        $map = static fn (Collection $rows): array => $rows->map(static fn (LookupValue $row): array => [
            'code' => $row->code, 'label_key' => $row->label_key, 'value' => $row->numeric_value === null ? null : (float) $row->numeric_value,
            'currency' => $row->currency, 'jurisdiction' => $row->jurisdiction, 'text' => $row->text_value,
        ])->all();

        return [
            'innosuisse_caps' => $map($this->values(self::KIND_CAP)),
            'f24_tax_codes' => $map($this->values(self::KIND_F24)),
            'academic_partners' => $map($this->values(self::KIND_PARTNER)),
            'statutory_clauses' => $map($this->values(self::KIND_CLAUSE)),
            'project_types' => array_map(static fn (ProjectType $type): array => [
                'code' => $type->value, 'requires_cup' => $type->requiresCup(), 'swiss' => $type->isSwiss(), 'f24_tax_code' => $type->f24TaxCode(), 'installments' => $type->defaultInstallments(),
            ], ProjectType::cases()),
            'enums' => [
                'project_status' => ProjectStatus::values(),
                'contribution_type' => ContributionType::values(),
                'timesheet_status' => TimesheetStatus::values(),
                'compliance_status' => ComplianceStatus::values(),
                'quota_status' => QuotaStatus::values(),
                'energy_tier' => EnergyTier::values(),
                'pv_tier' => PvTier::values(),
                'gse_status' => GseStatus::values(),
                'dossier_status' => DossierStatus::values(),
                'pillar' => Pillar::values(),
                'light' => Light::values(),
                'regularization_documents' => RegularizationPlanner::DOCUMENT_TYPES,
            ],
        ];
    }
}
