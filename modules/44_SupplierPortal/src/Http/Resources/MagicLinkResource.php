<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\SupplierMagicLink;

/**
 * A magic link as the buyer sees it: where it went and what happened to it. The token is never shown (it is only in the
 * mail).
 *
 * @mixin SupplierMagicLink
 */
final class MagicLinkResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'supplier_id' => (string) $this->supplier_id,
            'purpose' => (string) $this->purpose,
            'subject_type' => $this->subject_type,
            'subject_id' => $this->subject_id,
            'sent_to' => $this->sent_to,
            'expires_at' => $this->expires_at->toIso8601String(),
            'redeemed_at' => $this->redeemed_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'is_usable' => $this->isUsable(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
