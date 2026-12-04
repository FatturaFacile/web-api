<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Http\Requests;

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Http\FormRequest;

/**
 * Filters of the search on Aruba itself (findInvoices): the creation window may not exceed the two days that Aruba allows.
 */
final class RemoteInvoiceSearchRequest extends FormRequest
{
    private const array DateFields = ['creation_start_date', 'creation_end_date', 'modified_start_date', 'modified_end_date'];

    private const array ArubaNames = [
        'creation_start_date' => 'creationStartDate', 'creation_end_date' => 'creationEndDate', 'sender_country' => 'senderCountry',
        'sender_vatcode' => 'senderVatcode', 'sender_fiscalcode' => 'senderFiscalcode', 'receiver_country' => 'receiverCountry',
        'receiver_vatcode' => 'receiverVatcode', 'receiver_fiscalcode' => 'receiverFiscalcode', 'document_type' => 'documentType',
        'modified_start_date' => 'modifiedStartDate', 'modified_end_date' => 'modifiedEndDate',
    ];

    public function authorize(): bool
    {
        return $this->user() !== null;
    }

    /**
     * @return array<string, array<int, mixed>>
     */
    public function rules(): array
    {
        return [
            'creation_start_date' => ['required', 'date'],
            'creation_end_date' => ['required', 'date', 'after_or_equal:creation_start_date'],
            'page' => ['sometimes', 'integer', 'min:1'],
            'size' => ['sometimes', 'integer', 'between:1,100'],
            'sender_country' => ['sometimes', 'string', 'size:2'],
            'sender_vatcode' => ['sometimes', 'string', 'max:30'],
            'sender_fiscalcode' => ['sometimes', 'string', 'max:30'],
            'receiver_country' => ['sometimes', 'string', 'size:2'],
            'receiver_vatcode' => ['sometimes', 'string', 'max:30'],
            'receiver_fiscalcode' => ['sometimes', 'string', 'max:30'],
            'status' => ['sometimes', 'string', 'max:30'],
            'document_type' => ['sometimes', 'string', 'max:10'],
            'modified_start_date' => ['sometimes', 'date'],
            'modified_end_date' => ['sometimes', 'date'],
        ];
    }

    /**
     * @return array<int, callable>
     */
    public function after(): array
    {
        return [function ($validator): void {
            $from = $this->input('creation_start_date');
            $to = $this->input('creation_end_date');

            if ($from && $to && CarbonImmutable::parse((string) $from)->addDays((int) config('aruba_einvoicing.search_window_days', 2))->lt(CarbonImmutable::parse((string) $to))) {
                $validator->errors()->add('creation_end_date', __('aruba.errors.search_window', ['days' => (int) config('aruba_einvoicing.search_window_days', 2)]));
            }
        }];
    }

    /**
     * The filters with the names of the Aruba API and ISO 8601 dates.
     *
     * @return array<string, mixed>
     */
    public function arubaFilters(): array
    {
        $mapped = [];

        foreach ($this->validated() as $key => $value) {
            $mapped[self::ArubaNames[$key] ?? $key] = in_array($key, self::DateFields, true) ? CarbonImmutable::parse((string) $value)->toIso8601String() : $value;
        }

        return $mapped;
    }
}
