<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use RuntimeException;

/**
 * Domain error of the plugin framework. The code is stable and translated by the dictionary of the module (PLUGINS.ERR.<code>, translation store seeded in
 * it / en / de / fr); the API answers an RFC 7807 problem whose detail is that text.
 */
final class PluginDomainException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    private function __construct(private readonly string $errorCode, private readonly array $context, private readonly int $httpStatus)
    {
        parent::__construct($errorCode);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function because(string $code, array $context = [], int $status = 422): self
    {
        return new self($code, $context, $status);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    /**
     * @return array<string, mixed>
     */
    public function context(): array
    {
        return $this->context;
    }

    public function status(): int
    {
        return $this->httpStatus;
    }

    public function render(Request $request): JsonResponse
    {
        /** @var object{error: callable(string, array<string, mixed>): string} $dictionary */
        $dictionary = app('plugins.dictionary');
        $detail = $dictionary->error($this->errorCode, $this->context);

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => $detail,
            'code' => $this->errorCode,
        ] + ($this->context === [] ? [] : ['context' => $this->context]), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
