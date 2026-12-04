<?php

declare(strict_types=1);

namespace Modules\Observability\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * Read-model payload (rule, incident, runbook, golden signals, SLO report, explorer hits, status page) already shaped by the query handlers: the
 * resource is the single place where it leaves the application layer, so a raw record never reaches a response.
 */
final class PayloadResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        /** @var array<string, mixed> $payload */
        $payload = is_array($this->resource) ? $this->resource : [];

        return $payload;
    }
}
