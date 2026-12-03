<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Security;

use Closure;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\Http;
use InvalidArgumentException;
use Throwable;

/**
 * Verifies an RS256 JSON Web Token against the signing keys a provider publishes (JWKS): signature, expiry, not before, audience, issuer and, for an
 * OpenID Connect id_token, the nonce. Only RS256 is accepted, so an "alg: none" or an HMAC token signed with a public key never passes.
 */
final class JwtVerifier
{
    private const int KeysTtlSeconds = 21600;

    public function __construct(private readonly JwkToPem $pem) {}

    /**
     * @param  list<string>  $audiences  accepted values of the "aud" claim
     * @param  Closure(string): bool  $issuerAccepted
     * @return array<string, mixed> the claims of the token
     *
     * @throws InvalidJwtException
     */
    public function verify(string $jwt, string $jwksUri, array $audiences, Closure $issuerAccepted, ?string $expectedNonce = null, int $leewaySeconds = 300): array
    {
        $parts = explode('.', $jwt);

        if (count($parts) !== 3) {
            throw new InvalidJwtException('The token is not a compact JWS.');
        }

        try {
            /** @var array<string, mixed> $header */
            $header = (array) json_decode(JwkToPem::base64UrlDecode($parts[0]), true, 8, JSON_THROW_ON_ERROR);
            /** @var array<string, mixed> $claims */
            $claims = (array) json_decode(JwkToPem::base64UrlDecode($parts[1]), true, 16, JSON_THROW_ON_ERROR);
            $signature = JwkToPem::base64UrlDecode($parts[2]);
        } catch (Throwable) {
            throw new InvalidJwtException('The token cannot be decoded.');
        }

        if (($header['alg'] ?? null) !== 'RS256' || ! isset($header['kid']) || ! is_string($header['kid'])) {
            throw new InvalidJwtException('Only RS256 tokens with a key id are accepted.');
        }

        $jwk = $this->keyFor($jwksUri, $header['kid']);

        if ($jwk === null) {
            throw new InvalidJwtException('Unknown signing key.');
        }

        try {
            $key = openssl_pkey_get_public($this->pem->convert($jwk));
        } catch (InvalidArgumentException) {
            throw new InvalidJwtException('Unusable signing key.');
        }

        if ($key === false || openssl_verify($parts[0].'.'.$parts[1], $signature, $key, OPENSSL_ALGO_SHA256) !== 1) {
            throw new InvalidJwtException('The signature does not match.');
        }

        $now = time();

        if (! isset($claims['exp']) || ! is_numeric($claims['exp']) || (int) $claims['exp'] + $leewaySeconds < $now) {
            throw new InvalidJwtException('The token is expired.');
        }

        if (isset($claims['nbf']) && is_numeric($claims['nbf']) && (int) $claims['nbf'] - $leewaySeconds > $now) {
            throw new InvalidJwtException('The token is not valid yet.');
        }

        $audience = $claims['aud'] ?? null;
        $audienceList = is_array($audience) ? array_map('strval', $audience) : [(string) $audience];

        if (array_intersect($audienceList, $audiences) === []) {
            throw new InvalidJwtException('The token was issued for another audience.');
        }

        if (! isset($claims['iss']) || ! is_string($claims['iss']) || ! $issuerAccepted($claims['iss'])) {
            throw new InvalidJwtException('The token was issued by an unexpected issuer.');
        }

        if ($expectedNonce !== null && ! hash_equals($expectedNonce, (string) ($claims['nonce'] ?? ''))) {
            throw new InvalidJwtException('The nonce does not match.');
        }

        return $claims;
    }

    /**
     * @return array<string, mixed>|null
     */
    private function keyFor(string $jwksUri, string $kid): ?array
    {
        $cacheKey = 'collaboration:jwks:'.hash('sha256', $jwksUri);

        foreach ([false, true] as $refresh) {
            if ($refresh) {
                // A new key id: the provider rotated its keys. One refresh per minute at most, so a flood of forged key ids cannot hammer the provider.
                if (! Cache::add($cacheKey.':refresh', 1, 60)) {
                    return null;
                }

                Cache::forget($cacheKey);
            }

            /** @var list<array<string, mixed>>|null $keys */
            $keys = Cache::get($cacheKey);

            if (! is_array($keys)) {
                $response = Http::acceptJson()->timeout(10)->get($jwksUri);
                $keys = $response->successful() ? array_values((array) $response->json('keys', [])) : [];

                // A failed or empty answer is not remembered: the next token asks again.
                if ($keys !== []) {
                    Cache::put($cacheKey, $keys, self::KeysTtlSeconds);
                }
            }

            foreach ($keys as $jwk) {
                if (is_array($jwk) && ($jwk['kid'] ?? null) === $kid) {
                    return $jwk;
                }
            }
        }

        return null;
    }
}
