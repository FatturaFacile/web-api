<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\VendorRatingProfile;

/**
 * The weighting and threshold profile of the vendor rating of the company.
 *
 * @mixin VendorRatingProfile
 */
final class VendorRatingProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            ...$this->toValueObject()->toArray(),
            'updated_by' => $this->updated_by,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }

    /**
     * The default profile is created on first read or first save; both answer 200 as documented, not the 201 a freshly created model would imply.
     */
    public function withResponse(Request $request, JsonResponse $response): void
    {
        $response->setStatusCode(200);
    }
}
