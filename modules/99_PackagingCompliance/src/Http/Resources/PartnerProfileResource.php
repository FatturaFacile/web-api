<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PackagingCompliance\Models\PartnerEnvironmentalProfile;

/**
 * @mixin PartnerEnvironmentalProfile
 */
final class PartnerProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'contact_id' => $this->contact_id,
            'conai_status' => $this->conai_status,
            'exemption_plafond_percentage' => (float) $this->exemption_plafond_percentage,
            'exemption_protocol_reference' => $this->exemption_protocol_reference,
            'exemption_valid_until' => $this->exemption_valid_until?->toDateString(),
            'display_mode' => $this->display_mode,
        ];
    }

    /**
     * The profile of a customer without one: a standard user.
     *
     * @return array<string, mixed>
     */
    public static function defaults(string $contactId): array
    {
        return [
            'contact_id' => $contactId,
            'conai_status' => 'STANDARD_UTILIZZATORE',
            'exemption_plafond_percentage' => 0.0,
            'exemption_protocol_reference' => null,
            'exemption_valid_until' => null,
            'display_mode' => null,
        ];
    }
}
