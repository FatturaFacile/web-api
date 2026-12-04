<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Http\Requests;

use Closure;
use Illuminate\Contracts\Validation\Validator;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\SupplierMaster\Domain\ValueObjects\CodiceFiscale;
use Modules\SupplierMaster\Domain\ValueObjects\Iban;
use Modules\SupplierMaster\Domain\ValueObjects\PartitaIva;
use Modules\SupplierMaster\Domain\ValueObjects\SwissUid;
use Modules\SupplierMaster\Services\SupplierProfileService;

/**
 * Master data of a supplier. The validation messages are translation keys (served by the translation store), so the
 * form shows them in the language of the user.
 */
final class UpdateSupplierProfileRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $isIt = $this->input('country_code') === 'IT';
        $isCh = $this->input('country_code') === 'CH';

        return [
            'country_code' => ['required', Rule::in(['CH', 'IT'])],
            'legal_name' => ['required', 'string', 'max:255'],
            'trade_name' => ['nullable', 'string', 'max:255'],
            'supplier_type' => ['required', Rule::in((array) config('supplier_master.supplier_types'))],
            'qualification_status' => ['sometimes', Rule::in(array_keys(SupplierProfileService::StatusMap))],
            'qualification_review_date' => ['nullable', 'date'],
            'qualification_notes' => ['nullable', 'string', 'max:2000'],
            'currency' => ['sometimes', 'string', 'size:3'],
            'payment_terms_code' => ['sometimes', 'nullable', 'string', 'max:50'],
            'incoterms' => ['sometimes', 'nullable', 'string', 'max:10'],
            'default_payment_method' => ['nullable', 'string', 'max:40'],
            'minimum_order_value' => ['nullable', 'numeric', 'min:0'],
            'lead_time_days' => ['nullable', 'integer', 'min:0', 'max:3650'],
            'framework_contract_id' => ['nullable', 'uuid'],
            'price_list_id' => ['nullable', 'uuid'],

            'uid_number' => [Rule::requiredIf($isCh), 'nullable', 'string', 'max:30', $this->rule(static fn (string $value): bool => SwissUid::isValid($value), 'supplier_master.validation.uid_invalid')],
            'ch_vat_liable' => ['sometimes', 'boolean'],
            'ch_vat_rate' => ['nullable', 'numeric', Rule::in((array) config('supplier_master.switzerland.vat_rates'))],
            'avs_status' => ['nullable', Rule::in((array) config('supplier_master.switzerland.avs_statuses'))],
            'suva_number' => ['nullable', 'string', 'max:40'],
            'suva_status' => ['nullable', Rule::in((array) config('supplier_master.switzerland.suva_statuses'))],
            'legal_form' => ['nullable', 'string', 'max:40'],
            'legal_seat' => ['nullable', 'string', 'max:150'],
            'iban' => ['nullable', 'string', 'max:40', $this->rule(static fn (string $value): bool => Iban::isValid($value), 'supplier_master.validation.iban_invalid')],
            'qr_reference_type' => ['nullable', Rule::in(['QRR', 'SCOR', 'NON'])],
            'bic' => ['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/'],
            'clearing_number' => ['nullable', 'string', 'max:10'],

            'partita_iva' => [Rule::requiredIf($isIt && ! filled($this->input('codice_fiscale'))), 'nullable', 'string', 'max:20', $this->rule(static fn (string $value): bool => PartitaIva::isValid($value), 'supplier_master.validation.partita_iva_invalid')],
            'codice_fiscale' => ['nullable', 'string', 'max:20', $this->rule(static fn (string $value): bool => CodiceFiscale::isValid($value), 'supplier_master.validation.codice_fiscale_invalid')],
            'sdi_code' => ['nullable', 'string', 'regex:/^[A-Za-z0-9]{7}$/'],
            'pec_email' => ['nullable', 'email:rfc', 'max:255'],
            'regime_fiscale' => ['nullable', Rule::in((array) config('supplier_master.italy.regimi_fiscali'))],
            'split_payment' => ['sometimes', 'boolean'],
            'withholding_enabled' => ['sometimes', 'boolean'],
            'withholding_rate' => ['nullable', 'numeric', 'min:0', 'max:100', Rule::requiredIf($this->boolean('withholding_enabled'))],
            'withholding_taxable_base_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'withholding_reason_code' => ['nullable', Rule::in((array) config('supplier_master.italy.withholding_reason_codes')), Rule::requiredIf($this->boolean('withholding_enabled'))],
            'pension_fund_enabled' => ['sometimes', 'boolean'],
            'pension_fund_type' => ['nullable', Rule::in((array) config('supplier_master.italy.pension_fund_types')), Rule::requiredIf($this->boolean('pension_fund_enabled'))],
            'pension_fund_rate' => ['nullable', 'numeric', 'min:0', 'max:100', Rule::requiredIf($this->boolean('pension_fund_enabled'))],
            'virtual_stamp_duty' => ['sometimes', 'boolean'],

            'addresses' => ['sometimes', 'array', 'max:20'],
            'addresses.*.address_type' => ['required', Rule::in((array) config('supplier_master.address_types'))],
            'addresses.*.street' => ['required', 'string', 'max:255'],
            'addresses.*.postal_code' => ['required', 'string', 'max:20'],
            'addresses.*.city' => ['required', 'string', 'max:120'],
            'addresses.*.province' => ['nullable', 'string', 'max:60'],
            'addresses.*.country_code' => ['required', 'string', 'size:2'],
            'addresses.*.is_primary' => ['sometimes', 'boolean'],

            'contacts' => ['sometimes', 'array', 'max:50'],
            'contacts.*.contact_type' => ['required', Rule::in((array) config('supplier_master.contact_types'))],
            'contacts.*.name' => ['required', 'string', 'max:255'],
            'contacts.*.email' => ['nullable', 'email:rfc', 'max:255'],
            'contacts.*.phone' => ['nullable', 'string', 'max:50'],
            'contacts.*.job_title' => ['nullable', 'string', 'max:100'],
            'contacts.*.is_primary' => ['sometimes', 'boolean'],
        ];
    }

    public function withValidator(Validator $validator): void
    {
        $validator->after(function (Validator $validator): void {
            $iban = filled($this->input('iban')) ? Iban::tryFrom((string) $this->input('iban')) : null;
            $reference = $this->input('qr_reference_type');

            if ($iban === null || $reference === null) {
                return;
            }

            // A QR-IBAN is paired with a QR reference (QRR); a normal IBAN with a creditor reference (SCOR) or none.
            if (($iban->isQrIban() && $reference !== 'QRR') || (! $iban->isQrIban() && $reference === 'QRR')) {
                $validator->errors()->add('qr_reference_type', 'supplier_master.validation.qr_reference_mismatch');
            }
        });
    }

    /**
     * @param  Closure(string): bool  $check
     * @return Closure(string, mixed, Closure): void
     */
    private function rule(Closure $check, string $messageKey): Closure
    {
        return static function (string $attribute, mixed $value, Closure $fail) use ($check, $messageKey): void {
            if (is_string($value) && trim($value) !== '' && ! $check($value)) {
                $fail($messageKey);
            }
        };
    }
}
