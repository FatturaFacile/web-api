<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Services;

use App\Models\Contact;
use App\Models\ContactAddress;
use Illuminate\Support\Facades\DB;
use Modules\PosTerminal\Domain\Exceptions\PosException;

/**
 * Customers of the till: the quick creation at the counter (walk-in B2B or B2C, also created offline and sent with the order) and the
 * snapshot rows the clients cache. A customer that already exists (same P.IVA or Codice Fiscale, same UID) is reused, never duplicated.
 */
final class PosCustomerService
{
    /**
     * @param  array<string, mixed>  $input  company_name, first_name, last_name, vat_number, fiscal_code, sdi_code, pec, uid_number, email, country, address
     */
    public function findOrCreate(array $input): Contact
    {
        $country = strtoupper((string) ($input['country'] ?? 'IT'));
        $vat = $this->clean($input['vat_number'] ?? null);
        $fiscalCode = $this->clean($input['fiscal_code'] ?? null);
        $uid = $this->clean($input['uid_number'] ?? null);

        if (($input['company_name'] ?? null) === null && ($input['last_name'] ?? null) === null && ($input['first_name'] ?? null) === null) {
            throw PosException::because('customer_name_required');
        }

        return DB::transaction(function () use ($input, $country, $vat, $fiscalCode, $uid): Contact {
            $existing = Contact::query()
                ->where(static function ($query) use ($vat, $fiscalCode, $uid): void {
                    $query->whereRaw('1 = 0')
                        ->when($vat !== null, static fn ($q) => $q->orWhere('vat_number', $vat))
                        ->when($fiscalCode !== null, static fn ($q) => $q->orWhere('fiscal_code', $fiscalCode))
                        ->when($uid !== null, static fn ($q) => $q->orWhere('uid_number', $uid));
                })
                ->first();

            if ($existing instanceof Contact) {
                return $existing;
            }

            $contact = Contact::create([
                'type' => 'customer',
                'country' => $country,
                'company_name' => $this->clean($input['company_name'] ?? null),
                'first_name' => $this->clean($input['first_name'] ?? null),
                'last_name' => $this->clean($input['last_name'] ?? null),
                'email' => $this->clean($input['email'] ?? null),
                'vat_number' => $vat,
                'fiscal_code' => $fiscalCode,
                'uid_number' => $uid,
                'sdi_code' => $this->clean($input['sdi_code'] ?? null),
                'pec' => $this->clean($input['pec'] ?? null),
            ]);

            $address = $input['address'] ?? null;

            if (is_array($address) && array_filter($address) !== []) {
                ContactAddress::create([
                    'tenant_id' => $contact->tenant_id,
                    'contact_id' => $contact->id,
                    'type' => 'billing',
                    'street' => $address['street'] ?? null,
                    'house_number' => $address['house_number'] ?? null,
                    'postal_code' => $address['postal_code'] ?? null,
                    'city' => $address['city'] ?? null,
                    'state_canton' => $address['state_canton'] ?? null,
                    'country' => strtoupper((string) ($address['country'] ?? $country)),
                    'is_default' => true,
                ]);
            }

            return $contact;
        });
    }

    /**
     * Snapshot row of a customer, as cached by the clients.
     *
     * @return array<string, mixed>
     */
    public function row(Contact $contact): array
    {
        return [
            'id' => (string) $contact->id,
            'display_name' => $this->displayName($contact),
            'vat_number' => $contact->vat_number,
            'fiscal_code' => $contact->fiscal_code,
            'sdi_code' => $contact->sdi_code,
            'pec' => $contact->pec,
            'uid_number' => $contact->uid_number,
            'country' => $contact->country,
            'email' => $contact->email,
            'price_list_id' => $contact->price_list_id,
        ];
    }

    public function displayName(Contact $contact): string
    {
        $company = trim((string) $contact->company_name);

        return $company !== '' ? $company : trim($contact->first_name.' '.$contact->last_name);
    }

    private function clean(mixed $value): ?string
    {
        $text = trim((string) $value);

        return $text === '' ? null : $text;
    }
}
