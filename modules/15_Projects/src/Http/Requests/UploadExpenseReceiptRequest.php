<?php

declare(strict_types=1);

namespace Modules\Projects\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use OpenApi\Attributes as OA;

/**
 * The receipt of an expense line: an image or a PDF.
 */
#[OA\Schema(schema: 'ProjectsUploadExpenseReceiptRequest', required: ['receipt'], properties: [new OA\Property(property: 'receipt', type: 'string', format: 'binary')])]
final class UploadExpenseReceiptRequest extends FormRequest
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
        return ['receipt' => ['required', 'file', 'mimes:jpg,jpeg,png,webp,pdf', 'max:'.(int) config('project_timesheets.expenses.receipt_max_kb', 10240)]];
    }
}
