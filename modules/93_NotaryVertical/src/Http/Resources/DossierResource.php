<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\NotaryVertical\Models\ChecklistItem;
use Modules\NotaryVertical\Models\DeedDossier;
use Modules\NotaryVertical\Models\DossierAsset;
use Modules\NotaryVertical\Models\DossierParty;

/**
 * @mixin DeedDossier
 */
final class DossierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $data = [
            'id' => $this->id,
            'dossier_code' => $this->dossier_code,
            'jurisdiction' => $this->jurisdiction->value,
            'canton' => $this->canton,
            'category' => $this->category->value,
            'status' => $this->status->value,
            'property_scenario' => $this->property_scenario?->value,
            'stipulation_at' => $this->stipulation_at?->toIso8601String(),
            'notary_name' => $this->notary_name,
            'notary_code' => $this->notary_code,
            'client_contact_id' => $this->client_contact_id,
            'client_is_withholding_agent' => $this->client_is_withholding_agent,
            'declared_value' => $this->declared_value,
            'mortgage_amount' => $this->mortgage_amount,
            'previous_home_tax_paid' => $this->previous_home_tax_paid,
            'prezzo_valore' => $this->prezzo_valore,
            'acquisition_price' => $this->acquisition_price,
            'investments' => $this->investments,
            'holding_years' => $this->holding_years,
            'notes' => $this->notes,
            'aml' => [
                'risk_level' => $this->aml_risk_level->value,
                'score' => $this->aml_score,
                'status' => $this->aml_status->value,
                'pep' => $this->aml_pep,
                'high_risk_country' => $this->aml_high_risk_country,
                'complex_structure' => $this->aml_complex_structure,
                'identity_verified' => $this->aml_identity_verified,
                'cash_amount' => $this->aml_cash_amount,
                'beneficial_owners' => $this->aml_beneficial_owners ?? [],
                'reasons' => $this->aml_reasons ?? [],
                'sos_flagged' => $this->aml_sos_flagged,
                'sos_channel' => $this->aml_sos_channel->value,
                'sos_note' => $this->aml_sos_note,
                'assessed_at' => $this->aml_assessed_at?->toIso8601String(),
            ],
            'created_at' => $this->created_at?->toIso8601String(),
        ];

        if ($this->relationLoaded('repertoryEntry')) {
            $data['repertory'] = $this->repertoryEntry === null ? null : [
                'series' => $this->repertoryEntry->series->value,
                'year' => $this->repertoryEntry->year,
                'repertory_number' => $this->repertoryEntry->repertory_number,
                'collection_number' => $this->repertoryEntry->collection_number,
            ];
        }

        if ($this->relationLoaded('parties')) {
            $data['parties'] = $this->parties->map(static fn (DossierParty $party): array => [
                'id' => $party->id, 'role' => $party->role->value, 'name' => $party->name, 'fiscal_code' => $party->fiscal_code, 'uid' => $party->uid,
                'is_company' => $party->is_company, 'civil_status' => $party->civil_status, 'marital_regime' => $party->marital_regime->value, 'is_pep' => $party->is_pep,
            ])->all();
        }

        if ($this->relationLoaded('assets')) {
            $data['assets'] = $this->assets->map(static fn (DossierAsset $asset): array => [
                'id' => $asset->id, 'asset_type' => $asset->asset_type->value, 'description' => $asset->description, 'foglio' => $asset->foglio,
                'particella' => $asset->particella, 'subalterno' => $asset->subalterno, 'cadastral_category' => $asset->cadastral_category,
                'cadastral_income' => $asset->cadastral_income, 'is_appurtenance' => $asset->is_appurtenance, 'egrid' => $asset->egrid,
                'grundbuch_folio' => $asset->grundbuch_folio, 'zefix_uid' => $asset->zefix_uid, 'declared_price' => $asset->declared_price,
                'cadastral_value' => $asset->cadastral_value,
            ])->all();
        }

        if ($this->relationLoaded('checklist')) {
            $data['checklist'] = $this->checklist->map(static fn (ChecklistItem $item): array => [
                'id' => $item->id, 'item_type' => $item->item_type->value, 'status' => $item->status->value, 'reference' => $item->reference,
                'document_date' => $item->document_date?->toDateString(), 'instrument_kind' => $item->instrument_kind, 'serial_number' => $item->serial_number,
                'bank_name' => $item->bank_name, 'amount' => $item->amount, 'notes' => $item->notes,
            ])->all();
        }

        if ($this->relationLoaded('muiSubmissions')) {
            $data['mui_submissions'] = MuiResource::collection($this->muiSubmissions)->resolve();
        }

        if ($this->relationLoaded('escrowDeposits')) {
            $data['escrow_deposits'] = EscrowResource::collection($this->escrowDeposits)->resolve();
        }

        if ($this->relationLoaded('billingDocuments')) {
            $data['billing_documents'] = BillingDocumentResource::collection($this->billingDocuments)->resolve();
        }

        return $data;
    }
}
