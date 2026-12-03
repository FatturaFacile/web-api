<?php

declare(strict_types=1);

namespace App\Services\Auth\Security;

/**
 * The security rules that apply to a tenant, or to a user who belongs to several: the platform defaults tightened by
 * the tenant policy.
 */
final readonly class EffectivePolicy
{
    /**
     * @param  list<string>  $twoFactorRoles
     * @param  list<string>  $allowedMfaMethods  empty: every method is allowed
     * @param  list<string>  $allowedCountriesIso  empty: no country restriction
     * @param  list<string>  $allowedIpCidrs  empty: no address restriction
     */
    public function __construct(
        public int $passwordMinLength,
        public bool $passwordRequireMixedCase,
        public bool $passwordRequireNumbers,
        public bool $passwordRequireSymbols,
        public int $passwordHistoryCount,
        public ?int $passwordMaxAgeDays,
        public int $lockoutMaxAttempts,
        public int $lockoutMinutes,
        public ?int $sessionIdleTimeoutMinutes,
        public ?int $maxConcurrentSessions,
        public array $twoFactorRoles,
        public bool $ssoOnly,
        public bool $lockoutBackoff = false,
        public int $lockoutMaxMinutes = 1440,
        public bool $passwordCheckBreached = false,
        public array $allowedMfaMethods = [],
        public int $mfaGracePeriodHours = 0,
        public ?int $sessionAbsoluteTimeoutHours = null,
        public array $allowedCountriesIso = [],
        public array $allowedIpCidrs = [],
    ) {}

    /**
     * The stricter of two policies, field by field: used for a user who belongs to several tenants, where the password
     * is one and the strictest tenant wins.
     */
    public function strictest(self $other): self
    {
        $smallest = static fn (?int $a, ?int $b): ?int => $a === null ? $b : ($b === null ? $a : min($a, $b));

        return new self(
            max($this->passwordMinLength, $other->passwordMinLength),
            $this->passwordRequireMixedCase || $other->passwordRequireMixedCase,
            $this->passwordRequireNumbers || $other->passwordRequireNumbers,
            $this->passwordRequireSymbols || $other->passwordRequireSymbols,
            max($this->passwordHistoryCount, $other->passwordHistoryCount),
            $smallest($this->passwordMaxAgeDays, $other->passwordMaxAgeDays),
            $this->lockoutMaxAttempts === 0 ? $other->lockoutMaxAttempts : ($other->lockoutMaxAttempts === 0 ? $this->lockoutMaxAttempts : min($this->lockoutMaxAttempts, $other->lockoutMaxAttempts)),
            max($this->lockoutMinutes, $other->lockoutMinutes),
            $smallest($this->sessionIdleTimeoutMinutes, $other->sessionIdleTimeoutMinutes),
            $smallest($this->maxConcurrentSessions, $other->maxConcurrentSessions),
            array_values(array_unique([...$this->twoFactorRoles, ...$other->twoFactorRoles])),
            $this->ssoOnly && $other->ssoOnly,
            $this->lockoutBackoff || $other->lockoutBackoff,
            max($this->lockoutMaxMinutes, $other->lockoutMaxMinutes),
            $this->passwordCheckBreached || $other->passwordCheckBreached,
            $this->narrow($this->allowedMfaMethods, $other->allowedMfaMethods),
            min($this->mfaGracePeriodHours, $other->mfaGracePeriodHours),
            $smallest($this->sessionAbsoluteTimeoutHours, $other->sessionAbsoluteTimeoutHours),
            $this->narrow($this->allowedCountriesIso, $other->allowedCountriesIso),
            $this->narrow($this->allowedIpCidrs, $other->allowedIpCidrs),
        );
    }

    /**
     * Two allow lists combined: an empty list restricts nothing, two lists keep what both allow.
     *
     * @param  list<string>  $a
     * @param  list<string>  $b
     * @return list<string>
     */
    private function narrow(array $a, array $b): array
    {
        if ($a === []) {
            return $b;
        }

        if ($b === []) {
            return $a;
        }

        return array_values(array_intersect($a, $b));
    }
}
