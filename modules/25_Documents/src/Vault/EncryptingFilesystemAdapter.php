<?php

declare(strict_types=1);

namespace Modules\Documents\Vault;

use League\Flysystem\Config;
use League\Flysystem\FileAttributes;
use League\Flysystem\FilesystemAdapter;
use League\Flysystem\StorageAttributes;
use League\Flysystem\UnableToReadFile;
use League\Flysystem\UnableToRetrieveMetadata;
use League\Flysystem\UnableToWriteFile;

/**
 * Flysystem decorator that encrypts every file at rest (envelope encryption, AES-256-GCM).
 *
 * Layout of a stored file: `FFV1` | wrapIv(12) | wrapTag(16) | wrappedDataKey(32) | iv(12) | tag(16) | ciphertext.
 * The data key is random per file and wrapped by a key derived (HKDF) from the master key and the tenant found in the
 * path (`tenants/{tenantId}/...`), so a file of one tenant can never be opened with the key of another. GCM keeps the
 * ciphertext as long as the plain text. Files without the magic header are passed through untouched, which keeps
 * documents written before the vault was enabled readable.
 */
final class EncryptingFilesystemAdapter implements FilesystemAdapter
{
    public const string Magic = 'FFV1';

    /**
     * Bytes added in front of the ciphertext.
     */
    public const int Overhead = 4 + 12 + 16 + 32 + 12 + 16;

    private const string Cipher = 'aes-256-gcm';

    public function __construct(private readonly FilesystemAdapter $inner, private readonly string $masterKey) {}

    public function fileExists(string $path): bool
    {
        return $this->inner->fileExists($path);
    }

    public function directoryExists(string $path): bool
    {
        return $this->inner->directoryExists($path);
    }

    public function write(string $path, string $contents, Config $config): void
    {
        $this->inner->write($path, $this->encrypt($path, $contents), $config);
    }

    public function writeStream(string $path, $contents, Config $config): void
    {
        $plain = stream_get_contents($contents);

        if ($plain === false) {
            throw UnableToWriteFile::atLocation($path, 'The stream could not be read.');
        }

        $this->write($path, $plain, $config);
    }

    public function read(string $path): string
    {
        return $this->decrypt($path, $this->inner->read($path));
    }

    public function readStream(string $path)
    {
        $stream = fopen('php://temp', 'r+b');

        if ($stream === false) {
            throw UnableToReadFile::fromLocation($path, 'No temporary stream.');
        }

        fwrite($stream, $this->read($path));
        rewind($stream);

        return $stream;
    }

    public function delete(string $path): void
    {
        $this->inner->delete($path);
    }

    public function deleteDirectory(string $path): void
    {
        $this->inner->deleteDirectory($path);
    }

    public function createDirectory(string $path, Config $config): void
    {
        $this->inner->createDirectory($path, $config);
    }

    public function setVisibility(string $path, string $visibility): void
    {
        $this->inner->setVisibility($path, $visibility);
    }

    public function visibility(string $path): FileAttributes
    {
        return $this->inner->visibility($path);
    }

    public function mimeType(string $path): FileAttributes
    {
        $finfo = new \finfo(FILEINFO_MIME_TYPE);
        $mime = $finfo->buffer($this->read($path));

        if ($mime === false) {
            throw UnableToRetrieveMetadata::mimeType($path, 'The type could not be detected.');
        }

        return new FileAttributes($path, null, null, null, $mime);
    }

    public function lastModified(string $path): FileAttributes
    {
        return $this->inner->lastModified($path);
    }

    /**
     * The size of the plain text, so that a download announces the right Content-Length.
     */
    public function fileSize(string $path): FileAttributes
    {
        $attributes = $this->inner->fileSize($path);
        $size = $attributes->fileSize();

        if ($size !== null && $this->isEncrypted($path)) {
            $size = max(0, $size - self::Overhead);
        }

        return new FileAttributes($path, $size, $attributes->visibility(), $attributes->lastModified(), $attributes->mimeType());
    }

    /**
     * @return iterable<StorageAttributes>
     */
    public function listContents(string $path, bool $deep): iterable
    {
        return $this->inner->listContents($path, $deep);
    }

    public function move(string $source, string $destination, Config $config): void
    {
        $this->write($destination, $this->read($source), $config);
        $this->inner->delete($source);
    }

    public function copy(string $source, string $destination, Config $config): void
    {
        $this->write($destination, $this->read($source), $config);
    }

    /**
     * Encrypts a payload for the tenant of the path.
     */
    public function encrypt(string $path, string $plain): string
    {
        $dataKey = random_bytes(32);
        $wrapIv = random_bytes(12);
        $iv = random_bytes(12);
        $wrapTag = '';
        $tag = '';
        $wrapped = openssl_encrypt($dataKey, self::Cipher, $this->tenantKey($path), OPENSSL_RAW_DATA, $wrapIv, $wrapTag, self::Magic);
        $cipher = openssl_encrypt($plain, self::Cipher, $dataKey, OPENSSL_RAW_DATA, $iv, $tag, self::Magic);

        if ($wrapped === false || $cipher === false) {
            throw UnableToWriteFile::atLocation($path, 'Encryption failed.');
        }

        return self::Magic.$wrapIv.$wrapTag.$wrapped.$iv.$tag.$cipher;
    }

    /**
     * Decrypts what encrypt() produced; a payload without the header is returned as it is.
     */
    public function decrypt(string $path, string $stored): string
    {
        if (! str_starts_with($stored, self::Magic)) {
            return $stored;
        }

        if (strlen($stored) < self::Overhead) {
            throw UnableToReadFile::fromLocation($path, 'The encrypted file is truncated.');
        }

        $wrapIv = substr($stored, 4, 12);
        $wrapTag = substr($stored, 16, 16);
        $wrapped = substr($stored, 32, 32);
        $iv = substr($stored, 64, 12);
        $tag = substr($stored, 76, 16);
        $cipher = substr($stored, 92);

        $dataKey = openssl_decrypt($wrapped, self::Cipher, $this->tenantKey($path), OPENSSL_RAW_DATA, $wrapIv, $wrapTag, self::Magic);
        $plain = $dataKey === false ? false : openssl_decrypt($cipher, self::Cipher, $dataKey, OPENSSL_RAW_DATA, $iv, $tag, self::Magic);

        if ($plain === false) {
            throw UnableToReadFile::fromLocation($path, 'The file could not be decrypted: wrong key or tampered content.');
        }

        return $plain;
    }

    private function isEncrypted(string $path): bool
    {
        try {
            $stream = $this->inner->readStream($path);
            $head = fread($stream, 4);
            fclose($stream);

            return $head === self::Magic;
        } catch (\Throwable) {
            return false;
        }
    }

    private function tenantKey(string $path): string
    {
        $tenant = preg_match('#^tenants/([^/]+)/#', ltrim($path, '/'), $matches) === 1 ? $matches[1] : 'global';

        return hash_hkdf('sha256', $this->masterKey, 32, 'dms-vault:'.$tenant);
    }
}
