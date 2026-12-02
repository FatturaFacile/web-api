<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversalBankStatementImporter\Models\BankImportProfile;

/**
 * @mixin BankImportProfile
 */
final class ProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_account_id' => $this->bank_account_id,
            'code' => $this->code,
            'name' => $this->name,
            'description' => $this->description,
            'provider_type' => $this->provider_type->value,
            'file_format' => $this->file_format->value,
            'is_system_preset' => $this->is_system_preset,
            'is_active' => $this->is_active,
            'parser_config' => $this->config()->toArray(),
            'rules_count' => $this->whenCounted('rules'),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
