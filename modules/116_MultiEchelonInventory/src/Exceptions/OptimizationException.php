<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use RuntimeException;

/**
 * A business rule of the inventory optimization was refused. The `code` is a stable identifier for the clients and the key of the localized
 * detail in lang/{it,de,fr,en}/inventory_optimization.php (`errors.<code>`). Rendered as an RFC 7807 problem.
 */
final class OptimizationException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    private function __construct(private readonly string $errorCode, private readonly array $context, private readonly int $status)
    {
        parent::__construct($errorCode);
    }

    /**
     * @param  array<string, mixed>  $context  placeholders of the localized detail
     */
    public static function refuse(string $code, array $context = [], int $status = 422): self
    {
        return new self($code, $context, $status);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function status(): int
    {
        return $this->status;
    }

    /**
     * @return array<string, mixed>
     */
    public function context(): array
    {
        return $this->context;
    }

    public function render(Request $request): JsonResponse
    {
        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->status,
            'title' => $this->errorCode,
            'status' => $this->status,
            'detail' => __('inventory_optimization.errors.'.$this->errorCode, $this->context),
            'instance' => $request->getRequestUri(),
            'success' => false,
            'code' => $this->errorCode,
            'context' => $this->context,
        ], $this->status, ['Content-Type' => 'application/problem+json']);
    }
}
