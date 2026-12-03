<?php

declare(strict_types=1);

namespace App\Services\Auth\Security;

use Illuminate\Http\Request;

/**
 * Judges a request against the IP and country allow lists of a policy (Mod 114). A request must pass every list that is
 * set: an empty list restricts nothing. Loopback and private addresses are never judged by country.
 */
final class ConditionalAccess
{
    public function evaluate(EffectivePolicy $policy, Request $request): ConditionalAccessDecision
    {
        return $this->evaluateLists($policy->allowedIpCidrs, $policy->allowedCountriesIso, $request);
    }

    /**
     * The same judgement for lists that are not saved yet (used to refuse a rule that would lock the administrator out).
     *
     * @param  list<string>  $allowedIpCidrs
     * @param  list<string>  $allowedCountriesIso
     */
    public function evaluateLists(array $allowedIpCidrs, array $allowedCountriesIso, Request $request): ConditionalAccessDecision
    {
        $ip = $request->ip();
        $restrictsIp = $allowedIpCidrs !== [];
        $restrictsCountry = $allowedCountriesIso !== [];

        if (! $restrictsIp && ! $restrictsCountry) {
            return ConditionalAccessDecision::allow($ip);
        }

        if ($restrictsIp && ($ip === null || ! $this->ipAllowed($allowedIpCidrs, $ip))) {
            return ConditionalAccessDecision::deny(ConditionalAccessDecision::REASON_IP, $ip, null);
        }

        if (! $restrictsCountry) {
            return ConditionalAccessDecision::allow($ip);
        }

        if ($ip !== null && $this->isLocalAddress($ip)) {
            return ConditionalAccessDecision::allow($ip);
        }

        $country = $this->country($request);

        if ($country === null) {
            return config('conditional_access.unknown_country') === 'allow'
                ? ConditionalAccessDecision::allow($ip)
                : ConditionalAccessDecision::deny(ConditionalAccessDecision::REASON_COUNTRY, $ip, null);
        }

        return in_array($country, $allowedCountriesIso, true)
            ? ConditionalAccessDecision::allow($ip, $country)
            : ConditionalAccessDecision::deny(ConditionalAccessDecision::REASON_COUNTRY, $ip, $country);
    }

    /**
     * The ISO 3166-1 alpha-2 country the edge reported for the client, or null when unknown or untrusted.
     */
    public function country(Request $request): ?string
    {
        if (config('conditional_access.trust_country_headers') !== true) {
            return null;
        }

        foreach ((array) config('conditional_access.country_headers') as $header) {
            $value = strtoupper(trim((string) $request->header((string) $header)));

            if (in_array($value, CountryCodes::ALL, true)) {
                return $value;
            }
        }

        return null;
    }

    /**
     * @param  list<string>  $cidrs
     */
    private function ipAllowed(array $cidrs, string $ip): bool
    {
        foreach ($cidrs as $cidr) {
            if (Cidr::contains($cidr, $ip)) {
                return true;
            }
        }

        return false;
    }

    private function isLocalAddress(string $ip): bool
    {
        return filter_var($ip, FILTER_VALIDATE_IP, FILTER_FLAG_NO_PRIV_RANGE | FILTER_FLAG_NO_RES_RANGE) === false;
    }
}
