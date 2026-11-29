<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use Modules\NotaryVertical\Domain\Enums\AssetType;
use Modules\NotaryVertical\Domain\Enums\BillingDocumentKind;
use Modules\NotaryVertical\Domain\Enums\ChecklistItemType;
use Modules\NotaryVertical\Domain\Enums\ChecklistStatus;
use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\LedgerBucket;
use Modules\NotaryVertical\Domain\Enums\LedgerMovementType;
use Modules\NotaryVertical\Domain\Enums\MaritalRegime;
use Modules\NotaryVertical\Domain\Enums\MuiStatus;
use Modules\NotaryVertical\Domain\Enums\PartyRole;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Enums\RepertorySeries;
use Modules\NotaryVertical\Domain\Enums\RiskLevel;

/**
 * Catalogues of the vertical (codes only: the labels come from the translation dictionary): the enumerations, the Swiss cantons, the cadastral
 * categories of the appurtenances and the transitions a dossier or a submission may take.
 */
final class NotaryCatalog
{
    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        return [
            'jurisdictions' => Jurisdiction::values(),
            'cantons' => array_values((array) config('notary_vertical.cantons')),
            'deed_categories' => DeedCategory::values(),
            'dossier_statuses' => DossierStatus::values(),
            'dossier_transitions' => $this->transitions(DossierStatus::cases()),
            'property_scenarios' => PropertyScenario::values(),
            'party_roles' => PartyRole::values(),
            'marital_regimes' => MaritalRegime::values(),
            'asset_types' => AssetType::values(),
            'checklist_item_types' => ChecklistItemType::values(),
            'checklist_statuses' => ChecklistStatus::values(),
            'risk_levels' => RiskLevel::values(),
            'due_diligence_statuses' => DueDiligenceStatus::values(),
            'repertory_series' => RepertorySeries::values(),
            'mui_statuses' => MuiStatus::values(),
            'mui_transitions' => $this->transitions(MuiStatus::cases()),
            'escrow_statuses' => EscrowStatus::values(),
            'ledger_buckets' => LedgerBucket::values(),
            'ledger_movement_types' => LedgerMovementType::values(),
            'billing_document_kinds' => BillingDocumentKind::values(),
            'appurtenance_categories' => array_values((array) config('notary_vertical.italy.appurtenance_categories')),
            'required_checklist_items' => array_values((array) config('notary_vertical.ledger.checklist_items_real_estate')),
            'vat_rates' => ['IT' => config('notary_vertical.italy.vat_rate'), 'CH' => config('notary_vertical.switzerland.vat_rate')],
        ];
    }

    /**
     * @param  list<DossierStatus|MuiStatus>  $cases
     * @return array<string, list<string>>
     */
    private function transitions(array $cases): array
    {
        $map = [];

        foreach ($cases as $case) {
            $map[$case->value] = array_map(static fn (DossierStatus|MuiStatus $next): string => $next->value, $case->next());
        }

        return $map;
    }
}
