<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversalBankStatementImporter\Models\BankStatementImportBatch;

/**
 * @mixin BankStatementImportBatch
 */
final class BatchResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_account_id' => $this->bank_account_id,
            'bank_account' => $this->whenLoaded('bankAccount', fn (): array => ['id' => (string) $this->bankAccount->id, 'bank_name' => $this->bankAccount->bank_name, 'iban' => $this->bankAccount->iban]),
            'bank_import_profile_id' => $this->bank_import_profile_id,
            'profile' => $this->whenLoaded('profile', fn (): ?array => $this->profile === null ? null : ['id' => (string) $this->profile->id, 'name' => $this->profile->name, 'code' => $this->profile->code]),
            'bank_statement_id' => $this->bank_statement_id,
            'file_name' => $this->file_name,
            'file_hash_sha256' => $this->file_hash_sha256,
            'file_format' => $this->file_format->value,
            'statement_number' => $this->statement_number,
            'period_from' => $this->period_from?->toDateString(),
            'period_to' => $this->period_to?->toDateString(),
            'opening_balance' => $this->opening_balance,
            'closing_balance' => $this->closing_balance,
            'calculated_closing_balance' => $this->calculated_closing_balance,
            'balance_verified' => $this->balance_verified,
            'balance_discrepancy' => $this->balance_discrepancy,
            'currency' => $this->currency,
            'total_lines' => $this->total_lines,
            'imported_lines_count' => $this->imported_lines_count,
            'duplicate_lines_count' => $this->duplicate_lines_count,
            'error_lines_count' => $this->error_lines_count,
            'status' => $this->status->value,
            'warnings' => $this->warnings ?? [],
            'imported_by' => $this->imported_by,
            'imported_at' => $this->imported_at?->toIso8601String(),
        ];
    }
}
