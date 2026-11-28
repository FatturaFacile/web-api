<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\EquineVertical\Models\BillableExpense;

/**
 * @mixin BillableExpense
 */
final class ExpenseResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'dossier_id' => $this->dossier_id,
            'source' => $this->source->value,
            'description' => $this->description,
            'expense_date' => $this->expense_date->toDateString(),
            'amount_net' => (string) $this->amount_net,
            'vat_rate' => (string) $this->vat_rate,
            'billed' => $this->billed_at !== null,
        ];
    }
}
