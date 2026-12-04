<?php

declare(strict_types=1);

namespace App\Queries\Security;

use App\Models\Tenant;
use App\Models\User;
use App\Services\Auth\Security\EffectivePolicy;
use App\Services\Auth\Security\MfaMethods;
use App\Services\Auth\Security\TenantSecurityPolicies;
use App\Services\Auth\TwoFactorAuthentication;
use Illuminate\Support\Collection;

/**
 * Scores the tenant security policy and the real adoption of the second factor, category by category, and lists what to
 * change to gain the missing points, the largest first. Every text is a translation key served by the backend
 * dictionary (`security.posture.*`).
 */
final class GetTenantSecurityPostureScoreHandler
{
    /** Points of each category; they add up to 100. */
    private const WEIGHTS = [
        'password_strength' => 15,
        'breached_passwords' => 10,
        'mfa_enforcement' => 25,
        'mfa_adoption' => 20,
        'phishing_resistant' => 10,
        'conditional_access' => 10,
        'session_controls' => 10,
    ];

    /** Setting of the policy form that fixes each category, for the "jump to the setting" link of the clients. */
    private const SETTINGS = [
        'password_strength' => 'password',
        'breached_passwords' => 'password.check_breached',
        'mfa_enforcement' => 'two_factor.require_for',
        'mfa_adoption' => 'two_factor.report',
        'phishing_resistant' => 'two_factor.allowed_methods',
        'conditional_access' => 'conditional_access',
        'session_controls' => 'session',
    ];

    /** Minimum policy values that earn the points of a control. */
    private const MIN_PASSWORD_LENGTH = 12;

    private const MIN_PASSWORD_HISTORY = 5;

    private const MAX_IDLE_MINUTES = 60;

    private const MAX_ABSOLUTE_HOURS = 24;

    public function __construct(
        private readonly TenantSecurityPolicies $policies,
        private readonly TwoFactorAuthentication $twoFactor,
    ) {}

    /**
     * @return array{score: int, grade: string, categories: list<array<string, mixed>>, recommendations: list<array<string, mixed>>, mfa_adoption: array{enrolled: int, total: int, percent: float, passkey_users: int}}
     */
    public function handle(GetTenantSecurityPostureScoreQuery $query): array
    {
        $tenant = Tenant::query()->findOrFail($query->tenantId);
        $policy = $this->policies->forTenant($tenant);
        $adoption = $this->adoption($tenant);

        $fractions = [
            'password_strength' => $this->passwordStrength($policy),
            'breached_passwords' => $policy->passwordCheckBreached ? 1.0 : 0.0,
            'mfa_enforcement' => $this->enforcement($tenant, $policy),
            'mfa_adoption' => $adoption['total'] === 0 ? 1.0 : $adoption['enrolled'] / $adoption['total'],
            'phishing_resistant' => $this->phishingResistance($policy, $adoption['passkey_users']),
            'conditional_access' => ($policy->allowedIpCidrs !== [] ? 0.5 : 0.0) + ($policy->allowedCountriesIso !== [] ? 0.5 : 0.0),
            'session_controls' => $this->sessionControls($policy),
        ];

        $categories = [];
        $recommendations = [];
        $score = 0;

        foreach (self::WEIGHTS as $key => $max) {
            $points = (int) round($max * $fractions[$key]);
            $score += $points;

            $categories[] = [
                'key' => $key,
                'translation_key' => 'security.posture.category.'.$key,
                'score' => $points,
                'max' => $max,
                'status' => $points >= $max ? 'pass' : ($points > 0 ? 'partial' : 'fail'),
            ];

            if ($points < $max) {
                $recommendations[] = [
                    'key' => $key,
                    'translation_key' => 'security.posture.recommendation.'.$key,
                    'severity' => $this->severity($max - $points),
                    'points' => $max - $points,
                    'setting' => self::SETTINGS[$key],
                ];
            }
        }

        usort($recommendations, static fn (array $a, array $b): int => $b['points'] <=> $a['points']);

        $score = min(100, $score);

        return [
            'score' => $score,
            'grade' => $this->grade($score),
            'categories' => $categories,
            'recommendations' => $recommendations,
            'mfa_adoption' => $adoption,
        ];
    }

    private function passwordStrength(EffectivePolicy $policy): float
    {
        $checks = [
            $policy->passwordMinLength >= self::MIN_PASSWORD_LENGTH,
            $policy->passwordRequireMixedCase,
            $policy->passwordRequireNumbers,
            $policy->passwordRequireSymbols,
            $policy->passwordHistoryCount >= self::MIN_PASSWORD_HISTORY,
        ];

        return count(array_filter($checks)) / count($checks);
    }

    /**
     * Everyone required: full marks; only the listed roles: partly; nobody: none.
     */
    private function enforcement(Tenant $tenant, EffectivePolicy $policy): float
    {
        return match ($this->policies->twoFactorMode($tenant)) {
            'all' => 1.0,
            'roles' => $policy->twoFactorRoles === [] ? 0.0 : 0.6,
            default => 0.0,
        };
    }

    /**
     * Passkeys allowed (no restriction or listed) earn half; members who actually enrolled one earn the other half.
     */
    private function phishingResistance(EffectivePolicy $policy, int $passkeyUsers): float
    {
        $allowed = $policy->allowedMfaMethods === [] || array_intersect(MfaMethods::PHISHING_RESISTANT, $policy->allowedMfaMethods) !== [];

        if (! $allowed) {
            return 0.0;
        }

        return 0.5 + ($passkeyUsers > 0 ? 0.5 : 0.0);
    }

    private function sessionControls(EffectivePolicy $policy): float
    {
        $checks = [
            $policy->sessionIdleTimeoutMinutes !== null && $policy->sessionIdleTimeoutMinutes <= self::MAX_IDLE_MINUTES,
            $policy->sessionAbsoluteTimeoutHours !== null && $policy->sessionAbsoluteTimeoutHours <= self::MAX_ABSOLUTE_HOURS,
            $policy->lockoutMaxAttempts > 0,
        ];

        return count(array_filter($checks)) / count($checks);
    }

    /**
     * @return array{enrolled: int, total: int, percent: float, passkey_users: int}
     */
    private function adoption(Tenant $tenant): array
    {
        /** @var Collection<int, User> $members */
        $members = $tenant->users()->where('users.is_active', true)->get();
        $enrolled = 0;
        $passkeys = 0;

        foreach ($members as $member) {
            if ($this->twoFactor->isEnabled($member)) {
                $enrolled++;
            }

            if ($this->twoFactor->hasWebAuthn($member)) {
                $passkeys++;
            }
        }

        $total = $members->count();

        return [
            'enrolled' => $enrolled,
            'total' => $total,
            'percent' => $total === 0 ? 100.0 : round($enrolled / $total * 100, 1),
            'passkey_users' => $passkeys,
        ];
    }

    private function severity(int $missingPoints): string
    {
        return match (true) {
            $missingPoints >= 15 => 'high',
            $missingPoints >= 8 => 'medium',
            default => 'low',
        };
    }

    private function grade(int $score): string
    {
        return match (true) {
            $score >= 90 => 'A',
            $score >= 75 => 'B',
            $score >= 60 => 'C',
            $score >= 40 => 'D',
            default => 'E',
        };
    }
}
