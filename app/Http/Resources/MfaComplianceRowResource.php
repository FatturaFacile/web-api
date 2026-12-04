<?php

declare(strict_types=1);

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * One member in the second factor compliance report, as built by GetUsersWithoutMfaEnrolledReportHandler.
 *
 * @property array<string, mixed> $resource
 */
final class MfaComplianceRowResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return $this->resource;
    }
}
