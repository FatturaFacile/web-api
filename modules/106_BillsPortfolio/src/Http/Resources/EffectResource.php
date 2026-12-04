<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use App\Models\Contact;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Domain\Enums\EffectStatus;
use Modules\BillsPortfolio\Domain\Services\EffectStateMachine;
use Modules\BillsPortfolio\Models\PortfolioEffect;

/**
 * @mixin PortfolioEffect
 */
final class EffectResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $type = $this->effect_type;
        $from = $this->status;
        $next = array_values(array_map(
            static fn (EffectStatus $status): string => $status->value,
            array_filter(EffectStateMachine::allowed($from, $this->direction), static fn (EffectStatus $status): bool => EffectStateMachine::can($from, $status, $type)),
        ));

        return [
            'id' => $this->id,
            'protocol_number' => $this->protocol_number,
            'effect_type' => $this->effect_type->value,
            'direction' => $this->direction->value,
            'status' => $this->status->value,
            'allowed_transitions' => $next,
            'effect_number' => $this->effect_number,
            'issue_date' => $this->issue_date->toDateString(),
            'due_date' => $this->due_date->toDateString(),
            'amount' => (string) $this->amount,
            'currency' => $this->currency,
            'payment_place' => $this->payment_place,
            'domicile_bank_name' => $this->domicile_bank_name,
            'abi' => $this->abi,
            'cab' => $this->cab,
            'iban' => $this->iban,
            'swiss_iid' => $this->swiss_iid,
            'bic' => $this->bic,
            'customer_id' => $this->customer_id,
            'supplier_id' => $this->supplier_id,
            'customer' => $this->whenLoaded('customer', fn (): ?array => $this->contact($this->customer)),
            'supplier' => $this->whenLoaded('supplier', fn (): ?array => $this->contact($this->supplier)),
            'endorsed_to' => $this->whenLoaded('endorsedTo', fn (): ?array => $this->contact($this->endorsedTo)),
            'drawer_name' => $this->drawer_name,
            'drawee_name' => $this->drawee_name,
            'payee_name' => $this->payee_name,
            'stamp_rate_per_mille' => (string) $this->stamp_rate_per_mille,
            'stamp_duty_expected' => (string) $this->stamp_duty_expected,
            'stamp_duty_declared' => $this->stamp_duty_declared === null ? null : (string) $this->stamp_duty_declared,
            'stamp_duty_status' => $this->stamp_duty_status->value,
            'value_days' => $this->value_days,
            'renewed_from_effect_id' => $this->renewed_from_effect_id,
            'renewal_interest_amount' => (string) $this->renewal_interest_amount,
            'current_list_id' => $this->current_list_id,
            'endorsed_to_supplier_id' => $this->endorsed_to_supplier_id,
            'endorsed_at' => $this->endorsed_at?->toDateString(),
            'bank_account_id' => $this->bank_account_id,
            'settled_at' => $this->settled_at?->toDateString(),
            'registration_journal_entry_id' => $this->registration_journal_entry_id,
            'notes' => $this->notes,
            'attachments_count' => $this->whenCounted('attachments'),
            'attachments' => AttachmentResource::collection($this->whenLoaded('attachments')),
            'allocations' => AllocationResource::collection($this->whenLoaded('allocations')),
            'events' => EventResource::collection($this->whenLoaded('events')),
            'dossiers' => DossierResource::collection($this->whenLoaded('dossiers')),
            'renewals' => $this->whenLoaded('renewals', fn (): array => $this->renewals->map(static fn (PortfolioEffect $renewal): array => ['id' => $renewal->id, 'protocol_number' => $renewal->protocol_number, 'effect_number' => $renewal->effect_number, 'amount' => (string) $renewal->amount, 'due_date' => $renewal->due_date->toDateString(), 'status' => $renewal->status->value])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }

    /**
     * @return array<string, mixed>|null
     */
    private function contact(?Contact $contact): ?array
    {
        if ($contact === null) {
            return null;
        }

        return ['id' => $contact->id, 'name' => (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)), 'vat_number' => $contact->vat_number];
    }
}
