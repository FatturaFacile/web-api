<?php

declare(strict_types=1);

namespace Modules\UniversalBankStatementImporter\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\UniversalBankStatementImporter\Http\Requests\Concerns\BankImportRules;

/**
 * Raw rows of an uploaded CSV or spreadsheet for the visual column mapper. The reader settings (delimiter, encoding...) are optional: without them
 * the engine detects them.
 */
final class InspectStatementRequest extends FormRequest
{
    use BankImportRules;

    public function authorize(): bool
    {
        return true;
    }

    protected function prepareForValidation(): void
    {
        $this->decodeJsonFields(['parser_config']);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:20480', 'extensions:mt940,sta,940,swi,mt942,bai,bai2,ofx,qfx,qif,csv,tsv,txt,xlsx,xls,ods'],
            'parser_config' => ['nullable', 'array'],
            ...$this->parserConfigRules('parser_config'),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    public function parserConfig(): array
    {
        return (array) $this->input('parser_config', []);
    }
}
