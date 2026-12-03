<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Exceptions;

use Illuminate\Http\JsonResponse;
use Modules\CollaborationWorkspace\Application\Services\CollaborationDictionary;
use RuntimeException;

/**
 * A business rule of the collaboration module that refused a request. It renders itself as an RFC 7807 problem with the message of the seeded dictionary
 * in the language of the request.
 */
final class CollaborationException extends RuntimeException
{
    public function __construct(string $message, private readonly int $status = 422, public readonly string $reason = 'invalid')
    {
        parent::__construct($message);
    }

    /**
     * @param  array<string, mixed>  $replace
     */
    public static function because(string $reason, string $dictionaryKey, int $status = 422, array $replace = []): self
    {
        return new self(app(CollaborationDictionary::class)->message($dictionaryKey, $replace), $status, $reason);
    }

    public function render(): JsonResponse
    {
        return response()->json([
            'type' => 'https://httpstatuses.com/'.$this->status,
            'title' => 'Collaboration request refused',
            'status' => $this->status,
            'detail' => $this->getMessage(),
            'instance' => request()->getRequestUri(),
            'reason' => $this->reason,
        ], $this->status, ['Content-Type' => 'application/problem+json']);
    }
}
