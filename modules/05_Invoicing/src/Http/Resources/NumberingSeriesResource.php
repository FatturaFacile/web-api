<?php

declare(strict_types=1);

namespace Modules\Invoicing\Http\Resources;

use App\Models\DocumentSequence;
use App\Services\Sales\DocumentNumberingService;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * A numbering series with the number its next document will get. A series that has issued numbers is "in use": its
 * prefix and next number are frozen.
 *
 * @mixin DocumentSequence
 */
final class NumberingSeriesResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'document_type' => $this->document_type,
            'fiscal_year' => $this->fiscal_year,
            'prefix' => $this->prefix,
            'padding' => $this->padding,
            'last_number' => $this->last_number,
            'next_number' => $this->last_number + 1,
            'next_document_number' => DocumentNumberingService::format($this->prefix, $this->fiscal_year, $this->last_number + 1, $this->padding),
            'in_use' => $this->last_number > 0,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
