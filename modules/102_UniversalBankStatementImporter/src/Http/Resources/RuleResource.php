<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\UniversalBankStatementImporter\Models\BankRegexRule;

/**
 * @mixin BankRegexRule
 */
final class RuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'bank_import_profile_id' => $this->bank_import_profile_id,
            'priority' => $this->priority,
            'name' => $this->name,
            'is_active' => $this->is_active,
            'stop_on_match' => $this->stop_on_match,
            'match_field' => $this->match_field->value,
            'pattern' => $this->pattern,
            'conditions' => $this->conditions,
            'action_type' => $this->action_type->value,
            'extraction_group' => $this->extraction_group,
            'target_gl_account_id' => $this->target_gl_account_id,
            'tax_code_id' => $this->tax_code_id,
            'booking_template' => $this->booking_template,
            'learned_from_count' => $this->learned_from_count,
            'is_learned' => $this->is_learned,
            'is_system' => $this->tenant_id === null,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
