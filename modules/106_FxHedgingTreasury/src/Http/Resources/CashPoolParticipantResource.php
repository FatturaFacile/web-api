<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\GroupCashPoolParticipant;

/**
 * Cash pool participant.
 *
 * @mixin GroupCashPoolParticipant
 */
final class CashPoolParticipantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'pool_id' => $this->pool_id,
            'subsidiary_company_id' => $this->subsidiary_company_id,
            'subsidiary_bank_account_id' => $this->subsidiary_bank_account_id,
            'intercompany_current_account_id' => $this->intercompany_current_account_id,
            'jurisdiction' => $this->jurisdiction,
            'target_floor' => $this->target_floor === null ? null : (string) $this->target_floor,
            'target_ceiling' => $this->target_ceiling === null ? null : (string) $this->target_ceiling,
            'is_active' => $this->is_active,
        ];
    }
}
