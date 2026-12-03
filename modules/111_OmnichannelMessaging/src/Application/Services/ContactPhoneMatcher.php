<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use App\Models\Contact;
use Modules\OmnichannelMessaging\Domain\Telecom\E164PhoneNumberNormalizer;

/**
 * Finds the contact of an inbound phone number. Phones are stored in free format (spaces, dashes, a leading 0 or +41), so the comparison strips the
 * separators in SQL (portable REPLACE) and matches the last nine digits, then confirms the candidate with the E.164 normaliser.
 */
final class ContactPhoneMatcher
{
    public function __construct(private readonly E164PhoneNumberNormalizer $phones) {}

    public function find(string $phoneE164, string $defaultCountry = 'CH'): ?Contact
    {
        $key = $this->phones->matchKey($phoneE164);

        $candidates = Contact::query()
            ->whereNotNull('phone')
            ->whereRaw("REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(phone, ' ', ''), '-', ''), '.', ''), '(', ''), ')', '') LIKE ?", ['%'.$key])
            ->limit(10)
            ->get();

        foreach ($candidates as $contact) {
            if ($this->phones->normalize($contact->phone, $defaultCountry) === $phoneE164) {
                return $contact;
            }
        }

        return null;
    }
}
