<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\Relations\HasOne;
use Modules\NotaryVertical\Domain\Enums\DeedCategory;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Domain\Enums\DueDiligenceStatus;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Enums\PropertyScenario;
use Modules\NotaryVertical\Domain\Enums\RiskLevel;
use Modules\NotaryVertical\Domain\Enums\SosChannel;

/**
 * Instructional dossier (fascicolo istruttorio) of a deed.
 *
 * @property string $dossier_code
 * @property Jurisdiction $jurisdiction
 * @property string|null $canton
 * @property DeedCategory $category
 * @property DossierStatus $status
 * @property PropertyScenario|null $property_scenario
 * @property CarbonInterface|null $stipulation_at
 * @property string $notary_name
 * @property string $notary_code
 * @property string|null $client_contact_id
 * @property bool $client_is_withholding_agent
 * @property string $declared_value
 * @property string $mortgage_amount
 * @property string $previous_home_tax_paid
 * @property bool $prezzo_valore
 * @property string|null $acquisition_price
 * @property string|null $investments
 * @property int|null $holding_years
 * @property RiskLevel $aml_risk_level
 * @property int $aml_score
 * @property DueDiligenceStatus $aml_status
 * @property bool $aml_pep
 * @property bool $aml_high_risk_country
 * @property bool $aml_complex_structure
 * @property bool $aml_identity_verified
 * @property string $aml_cash_amount
 * @property list<array<string, mixed>>|null $aml_beneficial_owners
 * @property list<string>|null $aml_reasons
 * @property bool $aml_sos_flagged
 * @property SosChannel $aml_sos_channel
 * @property string|null $aml_sos_note
 * @property CarbonInterface|null $aml_assessed_at
 * @property string|null $notes
 */
final class DeedDossier extends BaseEnterpriseModel
{
    protected $table = 'notary_deed_dossiers';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'category' => DeedCategory::class,
            'status' => DossierStatus::class,
            'property_scenario' => PropertyScenario::class,
            'aml_risk_level' => RiskLevel::class,
            'aml_status' => DueDiligenceStatus::class,
            'aml_sos_channel' => SosChannel::class,
            'stipulation_at' => 'datetime',
            'aml_assessed_at' => 'datetime',
            'client_is_withholding_agent' => 'boolean',
            'prezzo_valore' => 'boolean',
            'aml_pep' => 'boolean',
            'aml_high_risk_country' => 'boolean',
            'aml_complex_structure' => 'boolean',
            'aml_identity_verified' => 'boolean',
            'aml_sos_flagged' => 'boolean',
            'aml_beneficial_owners' => 'array',
            'aml_reasons' => 'array',
            'declared_value' => 'decimal:2',
            'mortgage_amount' => 'decimal:2',
            'previous_home_tax_paid' => 'decimal:2',
            'acquisition_price' => 'decimal:2',
            'investments' => 'decimal:2',
            'aml_cash_amount' => 'decimal:2',
        ];
    }

    /** @return HasMany<DossierParty, $this> */
    public function parties(): HasMany
    {
        return $this->hasMany(DossierParty::class, 'dossier_id');
    }

    /** @return HasMany<DossierAsset, $this> */
    public function assets(): HasMany
    {
        return $this->hasMany(DossierAsset::class, 'dossier_id');
    }

    /** @return HasMany<ChecklistItem, $this> */
    public function checklist(): HasMany
    {
        return $this->hasMany(ChecklistItem::class, 'dossier_id');
    }

    /** @return HasOne<RepertoryEntry, $this> */
    public function repertoryEntry(): HasOne
    {
        return $this->hasOne(RepertoryEntry::class, 'dossier_id');
    }

    /** @return HasMany<MuiSubmission, $this> */
    public function muiSubmissions(): HasMany
    {
        return $this->hasMany(MuiSubmission::class, 'dossier_id');
    }

    /** @return HasMany<EscrowDeposit, $this> */
    public function escrowDeposits(): HasMany
    {
        return $this->hasMany(EscrowDeposit::class, 'dossier_id');
    }

    /** @return HasMany<LedgerMovement, $this> */
    public function movements(): HasMany
    {
        return $this->hasMany(LedgerMovement::class, 'dossier_id');
    }

    /** @return HasMany<BillingDocument, $this> */
    public function billingDocuments(): HasMany
    {
        return $this->hasMany(BillingDocument::class, 'dossier_id');
    }

    /** @return BelongsTo<Contact, $this> */
    public function client(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'client_contact_id');
    }
}
