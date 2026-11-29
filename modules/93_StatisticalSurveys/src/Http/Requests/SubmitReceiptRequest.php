<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Record the official protocol receipt of the delivery to UST/BFS eSurvey or ISTAT Statistica&Imprese, with the optional receipt file.
 */
final class SubmitReceiptRequest extends FormRequest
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
        return [
            'protocol_receipt_number' => ['required', 'string', 'max:120'],
            'submitted_at' => ['nullable', 'date'],
            'acknowledged' => ['sometimes', 'boolean'],
            'receipt_file' => ['nullable', 'file', 'mimes:pdf,xml,png,jpg,jpeg', 'max:5120'],
        ];
    }
}
