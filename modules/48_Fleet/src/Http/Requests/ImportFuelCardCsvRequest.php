<?php

declare(strict_types=1);

namespace Modules\Fleet\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Fleet\Services\Import\FleetCsvParser;

/**
 * A fuel card or Telepass CSV, uploaded as a file or sent as text, with the optional column mapping and the dry run flag.
 */
final class ImportFuelCardCsvRequest extends FleetFormRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['nullable', 'file', 'max:10240', 'required_without:csv_content'],
            'csv_content' => ['nullable', 'string', 'max:5000000', 'required_without:file'],
            'provider' => ['sometimes', Rule::in(FleetCsvParser::Providers)],
            'column_mapping' => ['sometimes', 'array'],
            'column_mapping.*' => ['nullable', 'string', 'max:120'],
            'dry_run' => ['sometimes', 'boolean'],
            'default_vat_rate' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
