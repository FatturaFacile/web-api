<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Support;

use App\Models\Contact;

/**
 * Display name of a partner (company name, else first and last name).
 */
final class ContactLabel
{
    public static function of(?Contact $contact): ?string
    {
        if ($contact === null) {
            return null;
        }
        $company = trim((string) $contact->company_name);
        if ($company !== '') {
            return $company;
        }
        $person = trim(trim((string) $contact->first_name).' '.trim((string) $contact->last_name));

        return $person === '' ? null : $person;
    }
}
