<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Infrastructure;

use Illuminate\Contracts\Cache\LockTimeoutException;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaApiGroup;
use Modules\ArubaEInvoicing\Domain\Exceptions\ArubaApiException;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * OAuth tokens of a tenant. Authentication is limited to one call per minute and IP, so the tokens are kept in the configuration (encrypted) and a
 * lock makes concurrent jobs share one login: the first one signs in or refreshes, the others read the new token once the lock is free.
 * The access token lasts 30 minutes; the refresh token 60 minutes after its issue.
 */
final class ArubaTokenManager
{
    private const int LockSeconds = 60;

    private const int LockWaitSeconds = 20;

    public function __construct(private readonly ArubaRateLimiter $limiter) {}

    /**
     * @throws ArubaApiException when the credentials are missing, refused, or the authentication limit is reached
     */
    public function accessToken(ArubaConfiguration $configuration): string
    {
        if ($configuration->accessTokenIsValid()) {
            return (string) $configuration->access_token;
        }

        $lock = Cache::lock('aruba:token-lock:'.$configuration->getKey(), self::LockSeconds);

        try {
            $lock->block(self::LockWaitSeconds);
        } catch (LockTimeoutException) {
            throw ArubaApiException::rateLimited(self::LockWaitSeconds);
        }

        try {
            // Another worker may have renewed the token while this one was waiting for the lock.
            $configuration->refresh();

            if ($configuration->accessTokenIsValid()) {
                return (string) $configuration->access_token;
            }

            return $configuration->refreshTokenIsValid() ? $this->refresh($configuration) : $this->signIn($configuration);
        } finally {
            $lock->release();
        }
    }

    /**
     * Forget the tokens, e.g. after an HTTP 401: the next call signs in again.
     */
    public function invalidate(ArubaConfiguration $configuration): void
    {
        $configuration->forceFill([
            'access_token' => null,
            'access_token_expires_at' => null,
        ])->save();
    }

    /**
     * Sign in with the stored credentials. Used by the connection test as well.
     *
     * @throws ArubaApiException
     */
    public function signIn(ArubaConfiguration $configuration): string
    {
        if (! $configuration->hasCredentials()) {
            throw ArubaApiException::configuration('credentials_missing');
        }

        return $this->requestToken($configuration, [
            'grant_type' => 'password',
            'username' => (string) $configuration->username,
            'password' => (string) $configuration->password,
        ]);
    }

    private function refresh(ArubaConfiguration $configuration): string
    {
        try {
            return $this->requestToken($configuration, [
                'grant_type' => 'refresh_token',
                'refresh_token' => (string) $configuration->refresh_token,
            ]);
        } catch (ArubaApiException $e) {
            // A refresh token that Aruba no longer accepts is replaced by a new login.
            if ($e->category === ArubaApiException::BadRequest || $e->category === ArubaApiException::Unauthorized) {
                $configuration->forceFill(['refresh_token' => null, 'refresh_token_expires_at' => null])->save();

                return $this->signIn($configuration);
            }

            throw $e;
        }
    }

    /**
     * @param  array<string, string>  $form
     */
    private function requestToken(ArubaConfiguration $configuration, array $form): string
    {
        $this->limiter->hit($configuration, ArubaApiGroup::Auth);

        try {
            $response = Http::baseUrl($configuration->environmentEnum()->authUrl())
                ->timeout((int) config('aruba_einvoicing.timeout_seconds', 30))
                ->acceptJson()
                ->asForm()
                ->post('/auth/signin', $form);
        } catch (ConnectionException $e) {
            throw new ArubaApiException(__('aruba.errors.unreachable'), ArubaApiException::Network, previous: $e);
        }

        if ($response->failed()) {
            if ($response->status() === 429) {
                $this->limiter->cooldown($configuration, ArubaApiGroup::Auth, (int) $response->header('Retry-After') ?: null);
            }

            $description = (string) ($response->json('error_description') ?? $response->body());
            $configuration->forceFill(['last_error' => mb_substr($description, 0, 500)])->save();

            throw ArubaApiException::fromStatus($response->status(), $description, (string) $response->json('error'));
        }

        $expiresIn = max(60, (int) $response->json('expires_in', 1800));

        $configuration->forceFill([
            'access_token' => (string) $response->json('access_token'),
            'refresh_token' => (string) $response->json('refresh_token'),
            'access_token_expires_at' => now()->addSeconds($expiresIn),
            // The refresh token is valid for 60 minutes from its issue.
            'refresh_token_expires_at' => now()->addMinutes(60),
            'last_signin_at' => now(),
            'last_error' => null,
        ])->save();

        return (string) $configuration->access_token;
    }
}
