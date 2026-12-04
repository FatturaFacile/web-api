<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiCashier;

/**
 * @mixin OaiCashier
 */
final class CashierResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return ['id' => $this->id, 'remote_id' => $this->remote_id, 'fiscal_id' => $this->fiscal_id, 'name' => $this->name, 'email' => $this->email, 'status' => $this->status];
    }
}
