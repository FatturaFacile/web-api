<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\TransferPricing\Http\Resources\Concerns\ResolvesEntityNames;
use Modules\TransferPricing\Models\CountryFileDossier;

/**
 * @mixin CountryFileDossier
 */
final class DossierResource extends JsonResource
{
    use ResolvesEntityNames;

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->exists ? (string) $this->getKey() : null,
            'run_id' => $this->run_id,
            'run_code' => $this->runCode($this->run_id),
            'fiscal_year' => $this->fiscal_year,
            'scope' => $this->scope->value,
            'status' => $this->status->value,
            'it_country_file' => $this->it_country_file,
            'ch_estv_dossier' => $this->ch_estv_dossier,
            'cost_base_reconciliation' => $this->cost_base_reconciliation,
            'benefit_test_evidence' => $this->benefit_test_evidence,
            'checksum' => $this->checksum,
            'generated_at' => $this->generated_at->toIso8601String(),
            'verified_by' => $this->verified_by,
            'verified_at' => $this->verified_at?->toIso8601String(),
            'verification_note' => $this->verification_note,
            'locked_at' => $this->locked_at?->toIso8601String(),
        ];
    }
}
