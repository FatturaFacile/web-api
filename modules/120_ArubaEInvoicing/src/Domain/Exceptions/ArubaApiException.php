<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Domain\Exceptions;

use RuntimeException;
use Throwable;

/**
 * Aruba refused or could not process a call. `category` tells the callers whether a retry can help.
 */
class ArubaApiException extends RuntimeException
{
    public const string BadRequest = 'bad_request';

    public const string Unauthorized = 'unauthorized';

    public const string Forbidden = 'forbidden';

    public const string NotFound = 'not_found';

    public const string TooLarge = 'too_large';

    public const string RateLimited = 'rate_limited';

    public const string Server = 'server';

    public const string Network = 'network';

    public const string Validation = 'validation';

    public const string Configuration = 'configuration';

    public function __construct(
        string $message,
        public readonly string $category,
        public readonly ?int $httpStatus = null,
        public readonly ?string $arubaCode = null,
        public readonly ?int $retryAfterSeconds = null,
        ?Throwable $previous = null,
    ) {
        parent::__construct($message, $httpStatus ?? 0, $previous);
    }

    public static function fromStatus(int $status, string $body, ?string $arubaCode = null, ?int $retryAfter = null): self
    {
        $category = match (true) {
            $status === 400 => self::BadRequest,
            $status === 401 => self::Unauthorized,
            $status === 403 => self::Forbidden,
            $status === 404 => self::NotFound,
            $status === 413 => self::TooLarge,
            $status === 429 => self::RateLimited,
            $status >= 500 => self::Server,
            default => self::BadRequest,
        };

        return new self(mb_substr($body, 0, 500), $category, $status, $arubaCode, $retryAfter);
    }

    public static function rateLimited(int $retryAfterSeconds): self
    {
        return new self(__('aruba.errors.rate_limited', ['seconds' => $retryAfterSeconds]), self::RateLimited, 429, null, $retryAfterSeconds);
    }

    public static function configuration(string $key): self
    {
        return new self(__('aruba.errors.'.$key), self::Configuration);
    }

    /**
     * Whether the same call may succeed later without changing it.
     */
    public function isRetryable(): bool
    {
        return in_array($this->category, [self::RateLimited, self::Server, self::Network], true);
    }
}
