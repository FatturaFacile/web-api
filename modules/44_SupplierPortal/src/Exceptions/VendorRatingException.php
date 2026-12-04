<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use RuntimeException;

/**
 * A business rule of the vendor rating was refused. The `code` is a translation key (lang vendor_rating.errors.<code>, and
 * VENDOR_RATING.ERROR.<CODE> in the frontend dictionary). Rendered as an RFC 7807 problem.
 */
final class VendorRatingException extends RuntimeException
{
    /**
     * @param  list<string>  $codes  every violation found, the first one is the main code
     */
    public function __construct(private readonly string $errorCode, private readonly int $status = 422, private readonly array $codes = [])
    {
        parent::__construct($errorCode);
    }

    public function errorCode(): string
    {
        return $this->errorCode;
    }

    public function status(): int
    {
        return $this->status;
    }

    public function render(Request $request): JsonResponse
    {
        $codes = $this->codes === [] ? [$this->errorCode] : $this->codes;
        $detail = implode(' ', array_map(static fn (string $code): string => (string) __('vendor_rating.errors.'.$code), $codes));

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->status,
            'title' => $this->errorCode,
            'status' => $this->status,
            'detail' => $detail,
            'instance' => $request->getRequestUri(),
            'code' => $this->errorCode,
            'codes' => $codes,
            'message' => $detail,
        ], $this->status);
    }
}
