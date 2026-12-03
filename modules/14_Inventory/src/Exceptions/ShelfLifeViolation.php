<?php

declare(strict_types=1);

namespace Modules\Inventory\Exceptions;

use Illuminate\Http\JsonResponse;
use Modules\Inventory\Enums\ShelfLifeEnforcementMode;
use RuntimeException;

/**
 * A pick breaks the FEFO sequence or a customer's minimum residual shelf life and no valid manager override came with
 * it. `hard_block` answers 422, `warn_with_override` answers 409 (the operator must confirm with a manager's
 * authorization); an override that could not be authorized answers 403.
 */
final class ShelfLifeViolation extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $payload  the evaluation: violations, selected and recommended lot, requirement
     */
    private function __construct(
        string $message,
        public readonly string $errorCode,
        public readonly string $severity,
        public readonly int $status,
        public readonly array $payload = [],
    ) {
        parent::__construct($message);
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public static function blocked(array $payload): self
    {
        return new self(
            __('shelf_life.errors.hard_block'),
            'shelf_life.hard_block',
            ShelfLifeEnforcementMode::HardBlock->value,
            422,
            $payload,
        );
    }

    /**
     * @param  array<string, mixed>  $payload
     */
    public static function confirmationRequired(array $payload): self
    {
        return new self(
            __('shelf_life.errors.confirmation_required'),
            'shelf_life.confirmation_required',
            ShelfLifeEnforcementMode::WarnWithOverride->value,
            409,
            $payload,
        );
    }

    public static function notAuthorized(): self
    {
        return new self(__('shelf_life.errors.override_not_authorized'), 'shelf_life.override_not_authorized', ShelfLifeEnforcementMode::HardBlock->value, 403);
    }

    public function render(): JsonResponse
    {
        return response()->json([
            'type' => 'about:blank',
            'title' => $this->status === 403 ? 'Override not authorized' : 'Shelf-life or FEFO rule violated',
            'status' => $this->status,
            'detail' => $this->getMessage(),
            'message' => $this->getMessage(),
            'code' => $this->errorCode,
            'severity' => $this->severity,
            'requires_override' => $this->status !== 403,
            ...$this->payload,
        ], $this->status);
    }
}
