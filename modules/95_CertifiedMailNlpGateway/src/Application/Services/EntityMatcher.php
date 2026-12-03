<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Application\Services;

use App\Models\Contact;
use App\Models\EmployeeProfile;
use App\Models\LegalCase;
use App\Models\User;
use Modules\CertifiedMailNlpGateway\Domain\Enums\LinkedEntityType;
use Modules\CertifiedMailNlpGateway\Domain\ValueObjects\NlpAnalysis;
use Modules\Projects\Models\Project;

/**
 * Finds the ERP records a certified message is about: the customer or supplier by the PEC / IncaMail address, tax identifier (codice fiscale, P.IVA, UID-CHE)
 * or IBAN, the employee by the sender address of a user of the company, the legal case or the project by the case reference named in the act. All queries run
 * inside the active company (tenant scope).
 */
final class EntityMatcher
{
    /**
     * @param  list<string>  $addresses  sender and recipient addresses of the message
     * @return array<string, string|null> the link columns of the message (`customer_id`, `supplier_id`, `employee_id`, `legal_case_id`, `project_id`)
     */
    public function match(NlpAnalysis $analysis, array $addresses): array
    {
        $links = array_fill_keys(array_map(static fn (LinkedEntityType $type): string => $type->column(), LinkedEntityType::cases()), null);
        $addresses = array_values(array_unique(array_map('strtolower', array_filter($addresses))));

        $contact = $this->contact($analysis, $addresses);

        if ($contact !== null) {
            $column = str_contains(strtolower((string) $contact->type), 'supplier') ? 'supplier_id' : 'customer_id';
            $links[$column] = (string) $contact->getKey();
        }

        if ($analysis->caseReference !== null) {
            $case = LegalCase::query()->where('case_number', $analysis->caseReference)->first();
            $links['legal_case_id'] = $case === null ? null : (string) $case->getKey();

            $project = Project::query()->where('project_number', $analysis->caseReference)->first();

            if ($project !== null) {
                $links['project_id'] = (string) $project->getKey();
                $links['customer_id'] ??= $this->key($project->getAttribute('contact_id'));
            }

            if ($case !== null) {
                $links['customer_id'] ??= $this->key($case->getAttribute('client_id'));
            }
        }

        $links['employee_id'] = $this->employee($addresses);

        return $links;
    }

    private function key(mixed $value): ?string
    {
        return is_string($value) && $value !== '' ? $value : null;
    }

    /**
     * @param  list<string>  $addresses
     */
    private function contact(NlpAnalysis $analysis, array $addresses): ?Contact
    {
        $variants = $this->taxVariants($analysis->taxIds);

        if ($variants !== []) {
            $found = Contact::query()->where(static function ($query) use ($variants): void {
                $query->whereIn('vat_number', $variants)->orWhereIn('fiscal_code', $variants)->orWhereIn('uid_number', $variants);
            })->first();

            if ($found !== null) {
                return $found;
            }
        }

        if ($addresses !== []) {
            $found = Contact::query()->where(static function ($query) use ($addresses): void {
                foreach ($addresses as $address) {
                    $query->orWhereRaw('LOWER(pec) = ?', [$address])->orWhereRaw('LOWER(email) = ?', [$address]);
                }
            })->first();

            if ($found !== null) {
                return $found;
            }
        }

        if ($analysis->ibans !== []) {
            return Contact::query()->where(static function ($query) use ($analysis): void {
                $query->whereIn('iban', $analysis->ibans)->orWhereIn('qr_iban', $analysis->ibans);
            })->first();
        }

        return null;
    }

    /**
     * @param  list<string>  $taxIds
     * @return list<string> the spellings under which the identifiers are usually stored
     */
    private function taxVariants(array $taxIds): array
    {
        $variants = [];

        foreach ($taxIds as $id) {
            $variants[] = $id;
            $compact = (string) preg_replace('/[^A-Z0-9]/', '', strtoupper($id));
            $variants[] = $compact;

            if (str_starts_with($compact, 'IT') && strlen($compact) === 13) {
                $variants[] = substr($compact, 2);
            }

            if (str_starts_with($compact, 'CHE') && strlen($compact) === 12) {
                $digits = substr($compact, 3);
                $formatted = 'CHE-'.substr($digits, 0, 3).'.'.substr($digits, 3, 3).'.'.substr($digits, 6, 3);
                array_push($variants, $formatted, $formatted.' MWST', $formatted.' TVA', $formatted.' IVA', $digits);
            }
        }

        return array_values(array_unique($variants));
    }

    /**
     * @param  list<string>  $addresses
     */
    private function employee(array $addresses): ?string
    {
        if ($addresses === []) {
            return null;
        }

        $userIds = User::query()->where(static function ($query) use ($addresses): void {
            foreach ($addresses as $address) {
                $query->orWhereRaw('LOWER(email) = ?', [$address]);
            }
        })->pluck('id')->all();

        if ($userIds === []) {
            return null;
        }

        $profile = EmployeeProfile::query()->whereIn('user_id', $userIds)->first();

        return $profile === null ? null : (string) $profile->getKey();
    }
}
