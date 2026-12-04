<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Requests;

/**
 * PATCH /FR-configurations/{fiscal_id}/annuaire: registration at the French directory with the mandate of the signatory.
 */
final class UpdateAnnuaireRequest extends OpenApiInvoiceRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'start_date' => ['sometimes', 'nullable', 'date_format:Y-m-d'],
            'company' => ['required', 'array'],
            'company.name' => ['required', 'string', 'max:255'],
            'company.legal_form' => ['required', 'string', 'max:120'],
            'company.registered_address' => ['required', 'string', 'max:500'],
            'signatory' => ['required', 'array'],
            'signatory.name' => ['required', 'string', 'max:120'],
            'signatory.surname' => ['required', 'string', 'max:120'],
            'signatory.title' => ['required', 'string', 'max:120'],
            'signatory.email' => ['required', 'email', 'max:255'],
            'proof_of_authority' => ['required', 'string', 'max:15000000'],
            'place' => ['sometimes', 'nullable', 'string', 'max:120'],
            'previous_platform' => ['sometimes', 'array'],
            'previous_platform.name' => ['required_with:previous_platform', 'string', 'max:120'],
            'previous_platform.siren' => ['required_with:previous_platform', 'string', 'max:20'],
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function annuaire(): array
    {
        return $this->payload(['start_date', 'company', 'signatory', 'proof_of_authority', 'place', 'previous_platform']);
    }
}
