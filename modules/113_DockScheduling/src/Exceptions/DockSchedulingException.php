<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Exceptions;

use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\DockScheduling\Application\Services\DockSchedulingDictionary;
use RuntimeException;

/**
 * A business rule of the dock scheduling module was refused. The `code` is a stable identifier for the clients (slot_unavailable, ppe_incomplete,
 * booking_not_found, ...) and the suffix of the translation key DOCK_SCHEDULING.ERR.<code> (seeded in it / en / de / fr, and pl / ro for the kiosk).
 * Rendered as an RFC 7807 problem with the machine readable `context` of the refusal.
 */
final class DockSchedulingException extends RuntimeException
{
    /**
     * @param  array<string, mixed>  $context
     */
    public function __construct(string $message, private readonly string $errorCode = 'refused', private readonly array $context = [], private readonly int $status = 422)
    {
        parent::__construct($message);
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public static function refuse(string $code, string $message, array $context = [], int $status = 422): self
    {
        return new self($message, $code, $context, $status);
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
        $locale = $request->input('locale', $request->query('locale', $request->header('Accept-Language')));
        $detail = app(DockSchedulingDictionary::class)->error(is_string($locale) ? $locale : null, $this->errorCode, $this->context, $this->getMessage());

        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->status,
            'title' => $this->errorCode,
            'status' => $this->status,
            'detail' => $detail,
            'instance' => $request->getRequestUri(),
            'success' => false,
            'code' => $this->errorCode,
            'message' => $detail,
            'errors' => [$this->errorCode => [$detail]],
            'context' => (object) $this->context,
        ], $this->status);
    }
}
