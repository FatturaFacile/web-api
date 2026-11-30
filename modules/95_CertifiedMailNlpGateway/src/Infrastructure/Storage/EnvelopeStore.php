<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Infrastructure\Storage;

use Illuminate\Contracts\Filesystem\Filesystem;
use Illuminate\Support\Facades\Storage;

/**
 * Private store of the preserved envelopes and attachments. Every file is written once under a folder of its message and its SHA-256 is returned for the
 * chain of custody; file names are sanitized, never taken as paths.
 */
final class EnvelopeStore
{
    /**
     * @return array{path: string, sha256: string, size: int}
     */
    public function put(string $tenantId, string $messageId, string $fileName, string $content): array
    {
        $path = 'certified-mail/'.$tenantId.'/'.$messageId.'/'.$this->safeName($fileName);
        $this->disk()->put($path, $content);

        return ['path' => $path, 'sha256' => hash('sha256', $content), 'size' => strlen($content)];
    }

    public function get(string $path): ?string
    {
        $content = $this->disk()->get($path);

        return is_string($content) ? $content : null;
    }

    public function exists(string $path): bool
    {
        return $this->disk()->exists($path);
    }

    /**
     * The SHA-256 of the stored file, recomputed: lets the chain of custody be verified later.
     */
    public function hash(string $path): ?string
    {
        $content = $this->get($path);

        return $content === null ? null : hash('sha256', $content);
    }

    private function disk(): Filesystem
    {
        return Storage::disk((string) config('certified_mail.disk', 'local'));
    }

    private function safeName(string $name): string
    {
        $base = basename(str_replace('\\', '/', $name));
        $clean = (string) preg_replace('/[^A-Za-z0-9._-]+/', '_', $base);
        $clean = ltrim($clean, '.');

        return $clean === '' ? 'file' : substr($clean, 0, 120);
    }
}
