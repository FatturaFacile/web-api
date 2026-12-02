<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\PackagingCompliance\Application\Services\PackagingDictionary;
use RuntimeException;

/**
 * Business rule violation of the packaging module, rendered as an RFC 7807 problem with the detail taken from the translation store (PKG.ERR.<code>).
 */
final class PackagingComplianceException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    public function __construct(private readonly string $errorCode, private readonly array $context = [], private readonly int $httpStatus = 422)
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

    public function render(Request $request): JsonResponse
    {
        $dictionary = app(PackagingDictionary::class);
        $scalars = array_filter($this->context, 'is_scalar');

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->httpStatus,
            'title' => $this->errorCode,
            'status' => $this->httpStatus,
            'detail' => $dictionary->text($request->user()->locale ?? app()->getLocale(), 'PKG.ERR.'.$this->errorCode, $scalars),
            'code' => $this->errorCode,
        ] + ($this->context === [] ? [] : ['context' => $this->context]), $this->httpStatus, ['Content-Type' => 'application/problem+json']);
    }
}
