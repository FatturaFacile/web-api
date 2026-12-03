<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TaxPaymentCompliance\Models\VstDeclaration;

/**
 * @mixin VstDeclaration
 */
final class VstDeclarationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $days = (int) CarbonImmutable::today()->diffInDays($this->payment_deadline->startOfDay(), false);

        return [
            'id' => $this->id,
            'form_code' => $this->form_code,
            'tax_year' => $this->tax_year,
            'benefit_type' => $this->benefit_type,
            'beneficiary_name' => $this->beneficiary_name,
            'beneficiary_country' => $this->beneficiary_country,
            'resolution_date' => $this->resolution_date?->toDateString(),
            'due_date' => $this->due_date->toDateString(),
            'gross_amount' => $this->gross_amount,
            'rate_percent' => $this->rate_percent,
            'tax_amount' => $this->tax_amount,
            'net_amount' => $this->net_amount,
            'payment_deadline' => $this->payment_deadline->toDateString(),
            'days_remaining' => $this->isOpen() ? $days : null,
            'overdue' => $this->isOpen() && $days < 0,
            'paid_late' => $this->paid_on !== null && $this->paid_on->gt($this->payment_deadline),
            'status' => $this->status,
            'declared_at' => $this->declared_at?->toIso8601String(),
            'paid_on' => $this->paid_on?->toDateString(),
            'paid_amount' => $this->paid_amount,
            'payment_reference' => $this->payment_reference,
            'form_data' => $this->form_data,
            'notes' => $this->notes,
        ];
    }
}
