<?php

declare(strict_types=1);

namespace Modules\Documents\Services;

use App\Models\User;
use Illuminate\Http\UploadedFile;
use Illuminate\Validation\ValidationException;
use Modules\Documents\Models\DmsDocument;

/**
 * Receipt ingestion from the mobile camera: the photo is preprocessed (orientation, rotation, deskew, perspective crop,
 * optional enhancement, EXIF stripped), stored in the vault as the first version of a `mobile_camera` document with the
 * capture metadata, optionally linked to the record it belongs to (an expense, a project...), and queued for OCR at once.
 */
final readonly class DocumentCapture
{
    /**
     * Inject the collaborators.
     */
    public function __construct(
        private ReceiptImagePreprocessor $preprocessor,
        private DocumentLibrary $library,
        private DocumentOcrPipeline $ocr,
        private DocumentLinkRegistry $links,
    ) {}

    /**
     * @param  array<string, mixed>  $input  validated body of the capture request
     */
    public function capture(UploadedFile $file, array $input, User $user): DmsDocument
    {
        if (isset($input['linkable_type'], $input['linkable_id']) && $this->links->resolve((string) $input['linkable_type'], (string) $input['linkable_id']) === null) {
            throw ValidationException::withMessages(['linkable_id' => __('documents_errors.link.record_not_found')]);
        }

        $capture = (array) ($input['capture'] ?? []);
        $mime = (string) $file->getMimeType();
        $processed = $this->preprocessor->process((string) file_get_contents((string) $file->getRealPath()), $mime, $capture);

        $name = 'receipt-'.now()->format('Ymd-His').'.'.$processed['extension'];
        $temporary = (string) tempnam(sys_get_temp_dir(), 'dmscap');
        file_put_contents($temporary, $processed['content']);

        try {
            $upload = new UploadedFile($temporary, $name, $processed['mime_type'], null, true);

            $document = $this->library->create(
                [
                    'title' => (string) ($input['title'] ?? __('documents_errors.capture.default_title', ['date' => now()->format('Y-m-d H:i')])),
                    'document_type' => $input['document_type'] ?? 'receipt',
                    'folder_id' => $input['folder_id'] ?? null,
                    'is_confidential' => (bool) ($input['is_confidential'] ?? false),
                ],
                $upload,
                null,
                (bool) ($input['allow_duplicate'] ?? false),
                $input['tag_ids'] ?? [],
                $user,
                [
                    'source' => 'mobile_camera',
                    'capture_metadata' => [
                        ...$processed['metadata'],
                        'device' => $capture['device'] ?? null,
                        'app_version' => $capture['app_version'] ?? null,
                        'captured_at' => $capture['captured_at'] ?? null,
                    ],
                ]
            );
        } finally {
            @unlink($temporary);
        }

        if (isset($input['linkable_type'], $input['linkable_id'])) {
            $this->library->link($document, (string) $input['linkable_type'], (string) $input['linkable_id'], $user);
        }

        $version = $document->versions()->first();

        if ($version !== null && $this->ocr->canRead((string) $version->mime_type)) {
            $this->ocr->queueVersion($document, $version, $user);
        }

        return $document;
    }
}
