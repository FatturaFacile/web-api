<?php

declare(strict_types=1);

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * The security posture score of a tenant, as built by GetTenantSecurityPostureScoreHandler.
 *
 * @property array<string, mixed> $resource
 */
final class SecurityPostureResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource;
    }
}
