<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\DTOs;

use Modules\Wms\Vlm\Enums\VlmRequestStatus;

/**
 * The state of a request as the gateway reports it, already translated to the WMS statuses.
 */
final readonly class VlmStatusResult
{
    /**
     * @param  array<string, mixed>  $raw
     */
    public function __construct(
        public VlmRequestStatus $status,
        public ?string $quantity = null,
        public ?string $error = null,
        public array $raw = [],
    ) {}
}
