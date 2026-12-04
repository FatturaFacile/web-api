<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\DTOs;

/**
 * The gateway's answer to a request sent to a lift.
 */
final readonly class VlmDispatchResult
{
    /**
     * @param  array<string, mixed>  $response
     */
    public function __construct(
        public bool $accepted,
        public ?string $externalReference,
        public array $response = [],
        public ?string $error = null,
    ) {}
}
