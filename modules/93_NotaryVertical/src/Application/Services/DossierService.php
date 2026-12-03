<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Support\Arr;
use Illuminate\Support\Facades\DB;
use Modules\NotaryVertical\Domain\Enums\AssetType;
use Modules\NotaryVertical\Domain\Enums\ChecklistStatus;
use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\EscrowStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Enums\SosChannel;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Domain\Services\AmlAssessor;
use Modules\NotaryVertical\Domain\Services\ItalianTaxRules;
use Modules\NotaryVertical\Models\ChecklistItem;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\DossierAsset;
use Modules\NotaryVertical\Models\DossierParty;
use Modules\NotaryVertical\Models\EscrowDeposit;

/**
 * Life of the deed dossier: creation and changes (frozen at the stipulation), appearing parties, assets with the cadastral value, instructional
 * checklist, anti money laundering assessment, workflow transitions and the stipulation, which issues the repertory entry.
 */
final class DossierService
{
    /** Fields of the dossier a caller may write. */
    private const array FIELDS = [
        'jurisdiction', 'canton', 'category', 'property_scenario', 'notary_name', 'notary_code', 'client_contact_id', 'client_is_withholding_agent', 'declared_value',
        'mortgage_amount', 'previous_home_tax_paid', 'prezzo_valore', 'acquisition_price', 'investments', 'holding_years', 'notes',
    ];

    /** Targets the transition endpoint accepts; the other states are reached by the stipulation and by the MUI. */
    private const array MANUAL_TARGETS = [DossierStatus::DRAFT, DossierStatus::DUE_DILIGENCE, DossierStatus::READY_FOR_DEED, DossierStatus::ARCHIVED];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly NotarialTaxCalculatorService $calculator,
        private readonly DossierQuoteInput $quoteInput,
        private readonly RepertoryNumbering $numbering,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, DeedDossier>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = DeedDossier::query()->with('repertoryEntry')->orderByDesc('created_at');

        foreach (['status', 'category', 'jurisdiction'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['q'])) {
            $term = '%'.mb_strtolower((string) $filters['q']).'%';
            $query->where(static function ($inner) use ($term): void {
                $inner->whereRaw('LOWER(dossier_code) LIKE ?', [$term])
                    ->orWhereRaw('LOWER(notary_name) LIKE ?', [$term])
                    ->orWhereHas('parties', static fn ($parties) => $parties->whereRaw('LOWER(name) LIKE ?', [$term]));
            });
        }

        return $query->paginate($perPage);
    }

    /**
     * @throws NotaryException dossier_not_found
     */
    public function find(string $id): DeedDossier
    {
        return DeedDossier::query()->with(['parties', 'assets', 'checklist', 'repertoryEntry', 'muiSubmissions', 'escrowDeposits', 'billingDocuments'])->find($id)
            ?? throw NotaryException::because('dossier_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NotaryException canton_required, scenario_required
     */
    public function create(array $data, ?string $userId): DeedDossier
    {
        $this->assertConsistent($data);

        return DB::transaction(function () use ($data, $userId): DeedDossier {
            $tenantId = (string) $this->tenantContext->getTenantId();
            $payload = Arr::only($data, self::FIELDS);
            $payload['jurisdiction'] ??= Jurisdiction::IT->value;

            // Reloaded: the aml_* and other enum columns are filled by database defaults.
            return DeedDossier::query()->create($payload + [
                'tenant_id' => $tenantId,
                'dossier_code' => (string) ($data['dossier_code'] ?? $this->nextCode()),
                'status' => DossierStatus::DRAFT->value,
                'created_by' => $userId,
            ])->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NotaryException dossier_not_found, dossier_frozen
     */
    public function update(string $id, array $data): DeedDossier
    {
        $dossier = $this->find($id);

        if ($dossier->status->isStipulated()) {
            // The deed is signed: only the notes may still change.
            if (array_diff(array_keys(Arr::only($data, self::FIELDS)), ['notes']) !== []) {
                throw NotaryException::because('dossier_frozen');
            }
        } else {
            $this->assertConsistent($data + [
                'category' => $dossier->category->value,
                'jurisdiction' => $dossier->jurisdiction->value,
                'canton' => $dossier->canton,
                'property_scenario' => $dossier->property_scenario?->value,
            ]);
        }

        $dossier->update(Arr::only($data, self::FIELDS));

        return $this->find($id);
    }

    /**
     * Replaces the appearing parties.
     *
     * @param  list<array<string, mixed>>  $parties
     *
     * @throws NotaryException dossier_not_found, dossier_frozen
     */
    public function replaceParties(string $id, array $parties): DeedDossier
    {
        $dossier = $this->editable($id);

        DB::transaction(function () use ($dossier, $parties): void {
            DossierParty::query()->where('dossier_id', $dossier->id)->get()->each->delete();

            foreach ($parties as $party) {
                DossierParty::query()->create(Arr::only($party, ['role', 'name', 'fiscal_code', 'uid', 'is_company', 'civil_status', 'marital_regime', 'is_pep']) + [
                    'tenant_id' => (string) $dossier->tenant_id, 'dossier_id' => (string) $dossier->id,
                ]);
            }
        });

        return $this->find($id);
    }

    /**
     * Replaces the assets of the dossier; the cadastral value of an Italian property is computed from its income.
     *
     * @param  list<array<string, mixed>>  $assets
     *
     * @throws NotaryException dossier_not_found, dossier_frozen
     */
    public function replaceAssets(string $id, array $assets): DeedDossier
    {
        $dossier = $this->editable($id);
        $rules = new ItalianTaxRules((array) config('notary_vertical.italy'));
        $scenario = $dossier->property_scenario ?? PropertyScenario::SECONDA_CASA;

        DB::transaction(function () use ($dossier, $assets, $rules, $scenario): void {
            DossierAsset::query()->where('dossier_id', $dossier->id)->get()->each->delete();

            foreach ($assets as $asset) {
                $realEstate = ($asset['asset_type'] ?? null) === AssetType::REAL_ESTATE->value;
                $income = (float) ($asset['cadastral_income'] ?? 0);
                $cadastral = $realEstate && $income > 0 && $dossier->jurisdiction === Jurisdiction::IT
                    ? $rules->cadastralValueCents($income, (string) ($asset['cadastral_category'] ?? 'A/2'), $scenario)
                    : 0;

                DossierAsset::query()->create(Arr::only($asset, [
                    'asset_type', 'description', 'foglio', 'particella', 'subalterno', 'cadastral_category', 'cadastral_income', 'is_appurtenance', 'egrid', 'grundbuch_folio',
                    'zefix_uid', 'declared_price',
                ]) + [
                    'tenant_id' => (string) $dossier->tenant_id,
                    'dossier_id' => (string) $dossier->id,
                    'cadastral_value' => $this->decimal($cadastral),
                ]);
            }
        });

        return $this->find($id);
    }

    /**
     * Replaces the instructional checklist (documents and traced payments).
     *
     * @param  list<array<string, mixed>>  $items
     *
     * @throws NotaryException dossier_not_found, dossier_frozen
     */
    public function replaceChecklist(string $id, array $items): DeedDossier
    {
        $dossier = $this->editable($id);

        DB::transaction(function () use ($dossier, $items): void {
            ChecklistItem::query()->where('dossier_id', $dossier->id)->get()->each->delete();

            foreach ($items as $item) {
                ChecklistItem::query()->create(Arr::only($item, [
                    'item_type', 'status', 'reference', 'document_date', 'instrument_kind', 'serial_number', 'bank_name', 'amount', 'notes',
                ]) + ['tenant_id' => (string) $dossier->tenant_id, 'dossier_id' => (string) $dossier->id, 'status' => ChecklistStatus::PENDING->value]);
            }
        });

        return $this->find($id);
    }

    /**
     * Customer due diligence: stores the factors, the beneficial owners and the SOS flag, and scores the risk.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws NotaryException dossier_not_found
     */
    public function assessAml(string $id, array $data): DeedDossier
    {
        $dossier = $this->find($id);
        $config = (array) config('notary_vertical.italy');
        $assessor = new AmlAssessor((float) $config['cash_limit'], (int) $config['aml_enhanced_score']);
        $owners = array_values((array) ($data['beneficial_owners'] ?? []));
        $assessment = $assessor->assess([
            'pep' => (bool) ($data['pep'] ?? false) || $dossier->parties->contains(static fn (DossierParty $party): bool => $party->is_pep),
            'high_risk_country' => (bool) ($data['high_risk_country'] ?? false),
            'company_party' => $dossier->parties->contains(static fn (DossierParty $party): bool => $party->is_company),
            'beneficial_owner_identified' => $owners !== [],
            'cash_amount' => (float) ($data['cash_amount'] ?? 0),
            'deed_value' => (float) $dossier->declared_value,
            'complex_structure' => (bool) ($data['complex_structure'] ?? false),
            'identity_verified' => (bool) ($data['identity_verified'] ?? false),
        ]);
        $flagged = (bool) ($data['sos_flagged'] ?? false);

        $dossier->update([
            'aml_pep' => (bool) ($data['pep'] ?? false),
            'aml_high_risk_country' => (bool) ($data['high_risk_country'] ?? false),
            'aml_complex_structure' => (bool) ($data['complex_structure'] ?? false),
            'aml_identity_verified' => (bool) ($data['identity_verified'] ?? false),
            'aml_cash_amount' => $data['cash_amount'] ?? 0,
            'aml_beneficial_owners' => $owners,
            'aml_score' => $assessment['score'],
            'aml_risk_level' => $assessment['level'],
            'aml_status' => $assessment['status'],
            'aml_reasons' => $assessment['reasons'],
            'aml_sos_flagged' => $flagged,
            'aml_sos_channel' => $flagged ? ($dossier->jurisdiction === Jurisdiction::CH ? SosChannel::MROS : SosChannel::UIF)->value : SosChannel::NONE->value,
            'aml_sos_note' => $flagged ? ($data['sos_note'] ?? null) : null,
            'aml_assessed_at' => now(),
        ]);

        return $this->find($id);
    }

    /**
     * @throws NotaryException dossier_not_found, transition_not_allowed, invalid_transition, parties_required, assets_required, aml_not_completed,
     *                         checklist_incomplete, escrow_still_held
     */
    public function transition(string $id, DossierStatus $target): DeedDossier
    {
        $dossier = $this->find($id);

        if (! in_array($target, self::MANUAL_TARGETS, true)) {
            throw NotaryException::because('transition_not_allowed', ['status' => $target->value]);
        }

        if (! $dossier->status->canMoveTo($target)) {
            throw NotaryException::because('invalid_transition', ['from' => $dossier->status->value, 'to' => $target->value]);
        }

        if ($target === DossierStatus::READY_FOR_DEED) {
            $this->assertReady($dossier);
        }

        if ($target === DossierStatus::ARCHIVED && $dossier->escrowDeposits->contains(static fn (EscrowDeposit $deposit): bool => $deposit->status !== EscrowStatus::RELEASED)) {
            throw NotaryException::because('escrow_still_held');
        }

        $dossier->update(['status' => $target->value]);

        return $this->find($id);
    }

    /**
     * Signs the deed: issues the repertory entry (number, collection number, fees) and freezes the dossier.
     *
     * @throws NotaryException dossier_not_found, dossier_not_ready, repertory_already_issued
     */
    public function stipulate(string $id, ?CarbonImmutable $at, bool $collected): DeedDossier
    {
        return DB::transaction(function () use ($id, $at, $collected): DeedDossier {
            $dossier = DeedDossier::query()->whereKey($id)->lockForUpdate()->first() ?? throw NotaryException::because('dossier_not_found', [], 404);

            if ($dossier->status !== DossierStatus::READY_FOR_DEED) {
                throw NotaryException::because('dossier_not_ready', ['status' => $dossier->status->value]);
            }

            $date = $at ?? CarbonImmutable::now();
            $amounts = $this->quoteInput->repertoryAmounts($this->calculator->quote($this->quoteInput->fromDossier($dossier)));
            $dossier->load('parties');
            $summary = $dossier->parties->map(static fn (DossierParty $party): string => $party->name.' ('.$party->role->value.')')->implode('; ');

            $this->numbering->issue($dossier, $date, $amounts, $collected, $summary !== '' ? $summary : $dossier->notary_name);
            $dossier->update(['status' => DossierStatus::STIPULATED->value, 'stipulation_at' => $date]);

            return $this->find($id);
        });
    }

    /**
     * @throws NotaryException dossier_not_found, dossier_frozen
     */
    private function editable(string $id): DeedDossier
    {
        $dossier = $this->find($id);

        if ($dossier->status->isStipulated()) {
            throw NotaryException::because('dossier_frozen');
        }

        return $dossier;
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NotaryException canton_required, scenario_required
     */
    private function assertConsistent(array $data): void
    {
        $jurisdiction = (string) ($data['jurisdiction'] ?? Jurisdiction::IT->value);
        $category = DeedCategory::tryFrom((string) ($data['category'] ?? ''));

        if ($jurisdiction === Jurisdiction::CH->value && empty($data['canton'])) {
            throw NotaryException::because('canton_required');
        }

        if ($jurisdiction === Jurisdiction::IT->value && $category?->isRealEstate() === true && empty($data['property_scenario'])) {
            throw NotaryException::because('scenario_required');
        }
    }

    /**
     * @throws NotaryException parties_required, assets_required, aml_not_completed, checklist_incomplete
     */
    private function assertReady(DeedDossier $dossier): void
    {
        if ($dossier->parties->isEmpty()) {
            throw NotaryException::because('parties_required');
        }

        if ($dossier->category->isRealEstate() && $dossier->assets->isEmpty()) {
            throw NotaryException::because('assets_required');
        }

        if ($dossier->aml_status !== DueDiligenceStatus::COMPLETED) {
            throw NotaryException::because('aml_not_completed', ['status' => $dossier->aml_status->value]);
        }

        if ($dossier->category === DeedCategory::REAL_ESTATE_CONVEYANCE && $dossier->jurisdiction === Jurisdiction::IT) {
            $done = $dossier->checklist
                ->filter(static fn (ChecklistItem $item): bool => in_array($item->status, [ChecklistStatus::VERIFIED, ChecklistStatus::NOT_APPLICABLE], true))
                ->map(static fn (ChecklistItem $item): string => $item->item_type->value)->all();
            $missing = array_values(array_diff((array) config('notary_vertical.ledger.checklist_items_real_estate'), $done));

            if ($missing !== []) {
                throw NotaryException::because('checklist_incomplete', ['missing' => implode(', ', $missing)]);
            }
        }
    }

    private function nextCode(): string
    {
        $year = now()->format('Y');
        $count = DeedDossier::withTrashed()->count();

        do {
            $count++;
            $code = sprintf('FN-%s-%05d', $year, $count);
        } while (DeedDossier::withTrashed()->where('dossier_code', $code)->exists());

        return $code;
    }

    private function decimal(int $cents): string
    {
        return intdiv($cents, 100).'.'.str_pad((string) ($cents % 100), 2, '0', STR_PAD_LEFT);
    }
}
