<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\F24Delegation;

/**
 * @mixin F24Delegation
 */
final class F24DelegationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_account_id' => $this->bank_account_id,
            'taxpayer_fiscal_code' => $this->taxpayer_fiscal_code,
            'taxpayer_name' => $this->taxpayer_name,
            'taxpayer_first_name' => $this->taxpayer_first_name,
            'taxpayer_birth_date' => $this->taxpayer_birth_date?->toDateString(),
            'taxpayer_birth_place' => $this->taxpayer_birth_place,
            'taxpayer_birth_province' => $this->taxpayer_birth_province,
            'taxpayer_gender' => $this->taxpayer_gender,
            'payment_date' => $this->payment_date->toDateString(),
            'status' => $this->status,
            'total_debit' => (string) $this->total_debit,
            'total_credit' => (string) $this->total_credit,
            'total_payable' => (string) $this->total_payable,
            'file_name' => $this->file_name,
            'file_hash' => $this->file_hash,
            'validated_at' => $this->validated_at?->toIso8601String(),
            'generated_at' => $this->generated_at?->toIso8601String(),
            'has_compliance_visto' => (bool) $this->has_compliance_visto,
            'export_format' => $this->export_format,
            'entratel_file_name' => $this->entratel_file_name,
            'entratel_hash' => $this->entratel_hash,
            'exported_at' => $this->exported_at?->toIso8601String(),
            'submitted_at' => $this->submitted_at?->toIso8601String(),
            'submission_reference' => $this->submission_reference,
            'settled_at' => $this->settled_at?->toIso8601String(),
            'rejected_at' => $this->rejected_at?->toIso8601String(),
            'rejection_reason' => $this->rejection_reason,
            'quietanza_date' => $this->quietanza_date?->toDateString(),
            'quietanza_protocol' => $this->quietanza_protocol,
            'quietanza_bank_reference' => $this->quietanza_bank_reference,
            'quietanza_file_name' => $this->quietanza_file_name,
            'settlement_journal_id' => $this->settlement_journal_id,
            'compensation_journal_id' => $this->compensation_journal_id,
            'lines' => $this->whenLoaded('lines', fn () => $this->lines->map(static fn ($line): array => [
                'id' => $line->id,
                'section' => $line->section,
                'tax_code' => $line->tax_code,
                'institution_code' => $line->institution_code,
                'reference_number' => $line->reference_number,
                'installment' => $line->installment,
                'reference_period' => $line->reference_period,
                'reference_year' => $line->reference_year,
                'debit_amount' => (string) $line->debit_amount,
                'credit_amount' => (string) $line->credit_amount,
                'reference_period_to' => $line->reference_period_to,
                'line_kind' => $line->line_kind,
                'source_type' => $line->source_type,
                'source_id' => $line->source_id,
                'imu_flags' => $line->imu_flags,
                'description' => $line->description,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
