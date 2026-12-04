<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Domain\Telecom;

/**
 * Turns the phone numbers people type (0041 79 123 45 67, 079 123 45 67, (+39) 333-1234567, 0049 ...) into E.164 (+41791234567) and recognises the
 * countries the platform serves: Switzerland +41, Italy +39, Germany +49, France +33 and Austria +43; any other well formed international number is kept.
 */
final class E164PhoneNumberNormalizer
{
    /** Calling code => [country, minimum and maximum national significant digits]. */
    private const array COUNTRIES = [
        '41' => ['CH', 9, 9],
        '39' => ['IT', 6, 11],
        '49' => ['DE', 7, 13],
        '33' => ['FR', 9, 9],
        '43' => ['AT', 7, 13],
    ];

    private const array NATIONAL_PREFIX_STRIPPED = ['CH' => '41', 'DE' => '49', 'FR' => '33', 'AT' => '43'];

    /**
     * @param  string  $defaultCountry  ISO country used when the number is written nationally (CH, IT, DE, FR, AT)
     */
    public function normalize(?string $raw, string $defaultCountry = 'CH'): ?string
    {
        if ($raw === null) {
            return null;
        }

        $value = trim($raw);
        $plus = preg_match('/^[\s(]*\+/', $value) === 1;
        $digits = preg_replace('/\D+/', '', $value) ?? '';

        if ($digits === '') {
            return null;
        }

        if (! $plus && str_starts_with($digits, '00')) {
            $plus = true;
            $digits = substr($digits, 2);
        }

        if ($plus) {
            // "+41 (0) 79 ..." keeps the optional trunk zero out of the number.
            $digits = $this->dropTrunkZero($digits);
        } else {
            $digits = $this->fromNational($digits, strtoupper($defaultCountry));

            if ($digits === null) {
                return null;
            }
        }

        $e164 = '+'.$digits;

        return $this->isValid($e164) ? $e164 : null;
    }

    public function isValid(?string $e164): bool
    {
        if ($e164 === null || preg_match('/^\+[1-9]\d{6,14}$/', $e164) !== 1) {
            return false;
        }

        $known = $this->knownCountry($e164);

        if ($known === null) {
            return true;
        }

        $national = strlen($e164) - 1 - strlen($known['code']);

        return $national >= $known['min'] && $national <= $known['max'];
    }

    /**
     * CH, IT, DE, FR, AT or INTL.
     */
    public function countryOf(?string $e164): string
    {
        if ($e164 === null) {
            return 'INTL';
        }

        return $this->knownCountry($e164)['country'] ?? 'INTL';
    }

    /**
     * Swiss mobile ranges 75 to 79 (+41 75, 76, 77, 78, 79).
     */
    public function isSwissMobile(?string $e164): bool
    {
        return $e164 !== null && preg_match('/^\+41(7[5-9])\d{7}$/', $e164) === 1;
    }

    /**
     * Italian mobile numbers start with 3 after +39.
     */
    public function isItalianMobile(?string $e164): bool
    {
        return $e164 !== null && preg_match('/^\+393\d{8,9}$/', $e164) === 1;
    }

    /**
     * The same number without the plus, as the WhatsApp Cloud API wants it.
     */
    public function toDigits(string $e164): string
    {
        return ltrim($e164, '+');
    }

    /**
     * Last national digits, to match numbers stored in free format.
     */
    public function matchKey(string $e164, int $length = 9): string
    {
        return substr($this->toDigits($e164), -$length);
    }

    private function dropTrunkZero(string $digits): string
    {
        foreach (self::COUNTRIES as $key => [$country]) {
            $code = (string) $key;
            if ($country !== 'IT' && str_starts_with($digits, $code.'0')) {
                return $code.substr($digits, strlen($code) + 1);
            }
        }

        return $digits;
    }

    private function fromNational(string $digits, string $country): ?string
    {
        if (isset(self::NATIONAL_PREFIX_STRIPPED[$country])) {
            return str_starts_with($digits, '0') ? self::NATIONAL_PREFIX_STRIPPED[$country].substr($digits, 1) : null;
        }

        if ($country === 'IT') {
            // Italian numbers keep their leading 0 (landlines) and mobiles start with 3: both are written without a trunk prefix.
            return '39'.$digits;
        }

        return null;
    }

    /**
     * @return array{code: string, country: string, min: int, max: int}|null
     */
    private function knownCountry(string $e164): ?array
    {
        $digits = ltrim($e164, '+');

        foreach (self::COUNTRIES as $key => [$country, $min, $max]) {
            $code = (string) $key;
            if (str_starts_with($digits, $code)) {
                return ['code' => $code, 'country' => $country, 'min' => $min, 'max' => $max];
            }
        }

        return null;
    }
}
