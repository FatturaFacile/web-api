<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CollectionRemittances\Application\Commands\ProcessUnpaidRiBaOrSddReturnCommand;
use Modules\CollectionRemittances\Domain\Enums\RTransaction;
use Modules\CollectionRemittances\Http\Requests\Concerns\CollectionRules;

/**
 * Process the return file of the bank (CBI unpaids, camt.054, pain.002, LSV+) or register unpaids by hand; `preview` only lists the matches.
 */
final class ProcessUnpaidReturnRequest extends FormRequest
{
    use CollectionRules;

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
            'preview' => ['nullable', 'boolean'],
            'format' => ['nullable', Rule::in(['cbi', 'lsv', 'camt054', 'pain002']), 'required_with:file'],
            'file' => ['nullable', 'file', 'max:10240', 'required_without:entries'],
            'entries' => ['nullable', 'array', 'min:1', 'max:200', 'required_without:file'],
            'entries.*.item_id' => ['nullable', 'uuid', $this->inTenant('collection_remittance_items'), 'required_without:entries.*.end_to_end_id'],
            'entries.*.end_to_end_id' => ['nullable', 'string', 'max:35', 'required_without:entries.*.item_id'],
            'entries.*.reason_code' => ['required_with:entries', 'string', 'max:10'],
            'entries.*.reason_source' => ['nullable', Rule::in(['ISO', 'CBI', 'LSV'])],
            'entries.*.return_date' => ['nullable', 'date_format:Y-m-d'],
            'entries.*.bank_charges' => ['nullable', 'numeric', 'min:0'],
            'entries.*.penalty_rebill' => ['nullable', 'numeric', 'min:0'],
            'entries.*.r_transaction' => ['nullable', Rule::enum(RTransaction::class)],
            'return_date' => ['nullable', 'date_format:Y-m-d'],
            'default_bank_charges' => ['nullable', 'numeric', 'min:0'],
            'default_penalty_rebill' => ['nullable', 'numeric', 'min:0'],
        ];
    }

    public function toCommand(?string $userId): ProcessUnpaidRiBaOrSddReturnCommand
    {
        $data = $this->validated();
        $file = $this->file('file');

        return new ProcessUnpaidRiBaOrSddReturnCommand(
            format: $data['format'] ?? null,
            content: $file === null ? null : (string) file_get_contents($file->getRealPath()),
            manualEntries: array_values($data['entries'] ?? []),
            preview: (bool) ($data['preview'] ?? false),
            returnDate: $data['return_date'] ?? null,
            defaultBankCharges: number_format((float) ($data['default_bank_charges'] ?? 0), 2, '.', ''),
            defaultPenaltyRebill: number_format((float) ($data['default_penalty_rebill'] ?? 0), 2, '.', ''),
            userId: $userId,
        );
    }
}
