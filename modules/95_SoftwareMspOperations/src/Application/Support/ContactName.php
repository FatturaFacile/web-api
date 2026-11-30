<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Support;

use App\Models\Contact;

/**
 * Display name of a CRM contact: the company name, else first and last name.
 */
final class ContactName
{
    public static function of(?Contact $contact): ?string
    {
        if ($contact === null) {
            return null;
        }

        $company = trim((string) $contact->company_name);

        return $company !== '' ? $company : (trim($contact->first_name.' '.$contact->last_name) ?: null);
    }
}
