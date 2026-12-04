<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Domain\Exceptions;

use App\Http\Responses\ApiResponse;
use Illuminate\Http\JsonResponse;
use RuntimeException;
use Symfony\Component\HttpFoundation\Response;

/**
 * A rule of the AI governance gateway stopped the request. Rendered as RFC 7807 Problem Details with a translated title and detail.
 * The message of the exception is the translation key suffix of `ai_governance.errors.*`.
 */
class AiGovernanceException extends RuntimeException
{
    use ApiResponse;

    /**
     * @param  array<string, scalar|null>  $context  placeholders of the translated detail
     */
    public function __construct(
        private readonly string $errorKey,
        private readonly int $statusCode = Response::HTTP_UNPROCESSABLE_ENTITY,
        private readonly array $context = [],
    ) {
        parent::__construct($errorKey);
    }

    public function errorKey(): string
    {
        return $this->errorKey;
    }

    public function statusCode(): int
    {
        return $this->statusCode;
    }

    public function render(): JsonResponse
    {
        return $this->problemDetailsResponse(
            title: __('ai_governance.errors.'.$this->errorKey.'.title'),
            detail: __('ai_governance.errors.'.$this->errorKey.'.detail', array_map(static fn (mixed $value): string => (string) $value, $this->context)),
            status: $this->statusCode,
        );
    }
}
