<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Services;

use App\Models\Contact;

/**
 * Display name of a contact (workshop, agent, optician): the company name, else first and last name.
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

        $person = trim($contact->first_name.' '.$contact->last_name);

        return $person === '' ? null : $person;
    }
}
